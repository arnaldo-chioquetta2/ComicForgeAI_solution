using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services
{
    public class JsonParsingService
    {
        public bool TryParseReviewerApproval(string text, out bool approved, out string feedback)
        {
            approved = false; feedback = text ?? "";
            var normalized = text ?? "";
            var json = ExtractJson(text);
            if (json != null)
            {
                try
                {
                    var obj = JObject.Parse(json);
                    approved = obj["approved"] != null && obj["approved"].Value<bool>();
                    feedback = (string)obj["summary"] ?? text;
                    var changes = obj["requiredChanges"] as JArray;
                    if (changes != null) feedback += "\r\n" + string.Join("\r\n", changes.Select(x => "- " + x));
                    return true;
                }
                catch
                {
                    feedback = text ?? "";
                }
            }
            normalized = NormalizeForSearch(normalized);
            if (ContainsAny(normalized, "approved=true", "aprovado=true", "nenhuma inconsistencia encontrada", "sem inconsistencias", "tudo adequado"))
            {
                approved = true;
                return false;
            }
            if (ContainsAny(normalized, "approved=false", "aprovado=false", "reprovado", "nao aprovado", "inconsistencia encontrada", "foram identificadas inconsistencias"))
            {
                approved = false;
                return false;
            }
            approved = false;
            return false;
        }

        private static bool ContainsAny(string text, params string[] values)
        {
            return values.Any(value => text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0);
        }
        private static string NormalizeForSearch(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);
            foreach (var ch in normalized)
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }
        public void ApplyStoryJsonToProject(ComicProject project, string text)
        {
            TryApplyStoryJsonToProject(project, text);
        }

        public bool TryApplyStoryJsonToProject(ComicProject project, string text)
        {
            var json = ExtractJson(text); if (json == null) return false;
            JObject obj;
            try { obj = JObject.Parse(json); } catch { return false; }
            project.Characters.Clear(); project.Pages.Clear(); project.ImagePrompts.Clear();
            foreach (var c in obj["characters"] ?? new JArray())
                project.Characters.Add(new ComicCharacter { Name = TokenToText(c["name"]), Role = TokenToText(c["role"]), PhysicalDescription = TokenToText(c["physicalDescription"]), Clothing = TokenToText(c["clothing"]), VisualStyle = TokenToText(c["visualStyle"]), ColorPalette = TokenToText(c["colorPalette"]), PersonalityNotes = TokenToText(c["personalityNotes"]), ImagePrompt = TokenToText(c["imagePrompt"]) });
            foreach (var p in obj["pages"] ?? new JArray())
            {
                var page = new ComicPage { PageNumber = (int?)p["pageNumber"] ?? project.Pages.Count + 1 };
                foreach (var pn in p["panels"] ?? new JArray())
                {
                    var panel = new ComicPanel { PageNumber = page.PageNumber, PanelNumber = (int?)pn["panelNumber"] ?? page.Panels.Count + 1, SceneDescription = TokenToText(pn["sceneDescription"]), Dialogue = TokenToText(pn["dialogue"]), Narration = TokenToText(pn["narration"]), ImagePrompt = TokenToText(pn["imagePrompt"]), ImageStatus = PanelImageStatus.PromptReady };
                    foreach (var ch in pn["characters"] ?? new JArray()) panel.Characters.Add(ch.ToString());
                    page.Panels.Add(panel);
                    project.ImagePrompts.Add(new ImagePromptItem { PageNumber = panel.PageNumber, PanelNumber = panel.PanelNumber, Characters = panel.Characters.ToList(), Prompt = panel.ImagePrompt });
                }
                project.Pages.Add(page);
            }
            return project.Characters.Count > 0 || project.Pages.Count > 0 || project.ImagePrompts.Count > 0;
        }
        private static string TokenToText(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null) return "";
            if (token.Type == JTokenType.Array) return string.Join(", ", token.Select(TokenToText).Where(x => !string.IsNullOrWhiteSpace(x)));
            if (token.Type == JTokenType.Object) return token.ToString(Newtonsoft.Json.Formatting.None);
            return token.ToString();
        }
        private string ExtractJson(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            var start = text.IndexOf('{'); var end = text.LastIndexOf('}');
            if (start < 0 || end <= start) return null;
            var candidate = text.Substring(start, end - start + 1);
            return candidate;
        }
    }
}
