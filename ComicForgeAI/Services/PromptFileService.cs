using System.IO;

namespace ComicForgeAI.Services
{
    public class PromptFileService
    {
        public string LoadPrompt(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) throw new FileNotFoundException("Arquivo de prompt não encontrado.", path);
            return File.ReadAllText(path);
        }
    }
}
