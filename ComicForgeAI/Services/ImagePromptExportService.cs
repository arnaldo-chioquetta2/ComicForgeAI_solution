using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services
{
    public class ImagePromptExportService
    {
        public void ExportToTxt(List<ImagePromptItem> prompts, string outputPath)
        {
            var sb = new StringBuilder();
            foreach (var p in prompts) sb.AppendLine($"Página {p.PageNumber} - Quadro {p.PanelNumber}").AppendLine("Prompt:").AppendLine(p.Prompt).AppendLine();
            File.WriteAllText(outputPath, sb.ToString());
        }
        public void ExportToJson(List<ImagePromptItem> prompts, string outputPath) => File.WriteAllText(outputPath, JsonConvert.SerializeObject(prompts, Formatting.Indented));
    }
}
