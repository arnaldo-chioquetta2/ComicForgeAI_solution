using System.IO;
using System.Linq;

namespace ComicForgeAI.Helpers
{
    public static class FileHelper
    {
        public static string SanitizeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var clean = new string((name ?? "Projeto").Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
            return string.IsNullOrWhiteSpace(clean) ? "Projeto" : clean;
        }
    }
}
