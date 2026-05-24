using System;
using System.IO;

namespace ComicForgeAI.Services
{
    public class LogService
    {
        private readonly string _folder;
        public string ProjectLogFolder { get; set; }
        public event Action<string> LineWritten;
        public LogService(string folder) { _folder = folder; Directory.CreateDirectory(folder); }
        public void Info(string message) => Write("INFO", message, null);
        public void Warn(string message) => Write("WARN", message, null);
        public void Error(string message, Exception ex = null) => Write("ERROR", message, ex);
        private void Write(string level, string message, Exception ex)
        {
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {MaskKeys(message)}{(ex == null ? "" : Environment.NewLine + ex)}{Environment.NewLine}";
            File.AppendAllText(Path.Combine(_folder, $"app-{DateTime.Now:yyyy-MM-dd}.log"), line);
            if (!string.IsNullOrWhiteSpace(ProjectLogFolder))
            {
                Directory.CreateDirectory(ProjectLogFolder);
                File.AppendAllText(Path.Combine(ProjectLogFolder, $"project-{DateTime.Now:yyyy-MM-dd}.log"), line);
            }
            LineWritten?.Invoke(line);
        }
        private static string MaskKeys(string text) => string.IsNullOrEmpty(text) || text.Length < 12 ? text : text.Replace("sk-", "sk-****");
    }
}
