using System.Collections.Generic;
using System.IO;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services
{
    public class IniFileService
    {
        private readonly string _path;
        public IniFileService(string path) { _path = path; Directory.CreateDirectory(Path.GetDirectoryName(path)); if (!File.Exists(path)) SaveSettings(new AppSettings()); }
        public string Read(string section, string key, string defaultValue = "")
        {
            var data = LoadRaw();
            return data.ContainsKey(section) && data[section].ContainsKey(key) ? data[section][key] : defaultValue;
        }
        public void Write(string section, string key, string value)
        {
            var data = LoadRaw();
            if (!data.ContainsKey(section)) data[section] = new Dictionary<string, string>();
            data[section][key] = value ?? "";
            SaveRaw(data);
        }
        public AppSettings LoadSettings()
        {
            var s = new AppSettings();
            s.MixtralApiKey = Read("ApiKeys", "MixtralApiKey");
            s.GeminiApiKey = Read("ApiKeys", "GeminiApiKey");
            s.OpenAiApiKey = Read("ApiKeys", "OpenAiApiKey");
            s.GrogApiKey = Read("ApiKeys", "GrogApiKey");
            s.TextGenerationProvider = Read("Providers", "TextGenerationProvider", "Mixtral");
            s.ReviewProvider = Read("Providers", "ReviewProvider", "Mixtral");
            s.ImageGenerationProvider = Read("Providers", "ImageGenerationProvider", "Gemini");
            s.ImageAnalysisProvider = Read("Providers", "ImageAnalysisProvider", "Gemini");
            s.MixtralTextModel = Read("Models", "MixtralTextModel");
            s.GeminiTextModel = Read("Models", "GeminiTextModel");
            s.GeminiImageModel = Read("Models", "GeminiImageModel");
            s.OpenAiTextModel = Read("Models", "OpenAiTextModel");
            s.OpenAiImageModel = Read("Models", "OpenAiImageModel");
            s.GrogTextModel = Read("Models", "GrogTextModel", "llama-3.3-70b-versatile");
            s.GeneratorPromptPath = Read("Prompts", "GeneratorPromptPath");
            s.ReviewerPromptPath = Read("Prompts", "ReviewerPromptPath");
            s.DefaultProjectsFolder = Read("Project", "DefaultProjectsFolder", "Projects");
            s.DefaultTempFolder = Read("Project", "DefaultTempFolder", "Temp");
            s.DefaultRenderFolder = Read("Project", "DefaultRenderFolder", "Renders");
            s.DefaultPdfFolder = Read("Project", "DefaultPdfFolder", "PDF");
            s.DefaultLogsFolder = Read("Project", "DefaultLogsFolder", "Logs");
            s.MaxReviewIterations = int.TryParse(Read("Limits", "MaxReviewIterations", "10"), out var i) ? i : 10;
            s.VerifyResponse = Read("Limits", "VerifyResponse", "true").ToLower() == "true";
            s.DefaultPageCount = int.TryParse(Read("Limits", "DefaultPageCount", "0"), out i) ? i : 0;
            s.UseUserDefinedPageCount = Read("Limits", "UseUserDefinedPageCount", "true").ToLower() == "true";
            s.RenderImagesInternally = Read("Rendering", "RenderImagesInternally", "false").ToLower() == "true";
            s.ExportImagePromptsOnly = Read("Rendering", "ExportImagePromptsOnly", "true").ToLower() == "true";
            return s;
        }
        public void SaveSettings(AppSettings s)
        {
            Write("ApiKeys", "MixtralApiKey", s.MixtralApiKey); Write("ApiKeys", "GeminiApiKey", s.GeminiApiKey); Write("ApiKeys", "OpenAiApiKey", s.OpenAiApiKey); Write("ApiKeys", "GrogApiKey", s.GrogApiKey);
            Write("Providers", "TextGenerationProvider", s.TextGenerationProvider); Write("Providers", "ReviewProvider", s.ReviewProvider); Write("Providers", "ImageGenerationProvider", s.ImageGenerationProvider); Write("Providers", "ImageAnalysisProvider", s.ImageAnalysisProvider);
            Write("Models", "MixtralTextModel", s.MixtralTextModel); Write("Models", "GeminiTextModel", s.GeminiTextModel); Write("Models", "GeminiImageModel", s.GeminiImageModel); Write("Models", "OpenAiTextModel", s.OpenAiTextModel); Write("Models", "OpenAiImageModel", s.OpenAiImageModel); Write("Models", "GrogTextModel", s.GrogTextModel);
            Write("Prompts", "GeneratorPromptPath", s.GeneratorPromptPath); Write("Prompts", "ReviewerPromptPath", s.ReviewerPromptPath);
            Write("Project", "DefaultProjectsFolder", s.DefaultProjectsFolder); Write("Project", "DefaultTempFolder", s.DefaultTempFolder); Write("Project", "DefaultRenderFolder", s.DefaultRenderFolder); Write("Project", "DefaultPdfFolder", s.DefaultPdfFolder); Write("Project", "DefaultLogsFolder", s.DefaultLogsFolder);
            Write("Limits", "MaxReviewIterations", s.MaxReviewIterations.ToString()); Write("Limits", "VerifyResponse", s.VerifyResponse.ToString().ToLower()); Write("Limits", "DefaultPageCount", s.DefaultPageCount.ToString()); Write("Limits", "UseUserDefinedPageCount", s.UseUserDefinedPageCount.ToString().ToLower());
            Write("Rendering", "RenderImagesInternally", s.RenderImagesInternally.ToString().ToLower()); Write("Rendering", "ExportImagePromptsOnly", s.ExportImagePromptsOnly.ToString().ToLower());
        }
        private Dictionary<string, Dictionary<string, string>> LoadRaw()
        {
            var result = new Dictionary<string, Dictionary<string, string>>();
            var section = "";
            if (!File.Exists(_path)) return result;
            foreach (var line in File.ReadAllLines(_path))
            {
                var t = line.Trim(); if (t == "" || t.StartsWith(";")) continue;
                if (t.StartsWith("[") && t.EndsWith("]")) { section = t.Trim('[', ']'); if (!result.ContainsKey(section)) result[section] = new Dictionary<string, string>(); continue; }
                var ix = t.IndexOf('='); if (ix > -1 && section != "") result[section][t.Substring(0, ix).Trim()] = t.Substring(ix + 1).Trim();
            }
            return result;
        }
        private void SaveRaw(Dictionary<string, Dictionary<string, string>> data)
        {
            using (var sw = new StreamWriter(_path, false))
                foreach (var sec in data) { sw.WriteLine("[" + sec.Key + "]"); foreach (var kv in sec.Value) sw.WriteLine(kv.Key + "=" + kv.Value); sw.WriteLine(); }
        }
    }
}
