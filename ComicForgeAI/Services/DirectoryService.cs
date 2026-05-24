using System;
using System.IO;

namespace ComicForgeAI.Services
{
    public class DirectoryService
    {
        public string BaseFolder { get; }
        public string ConfigFolder => Path.Combine(BaseFolder, "Config");
        public string ProjectsFolder => Path.Combine(BaseFolder, "Projects");
        public string TempFolder => Path.Combine(BaseFolder, "Temp");
        public string LogsFolder => Path.Combine(BaseFolder, "Logs");
        public string ExportsFolder => Path.Combine(BaseFolder, "Exports");

        public DirectoryService()
        {
            BaseFolder = AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                Directory.CreateDirectory(Path.Combine(BaseFolder, "Config"));
            }
            catch
            {
                BaseFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ComicForgeAI");
            }
        }

        public void EnsureApplicationDirectories()
        {
            foreach (var path in new[] { ConfigFolder, ProjectsFolder, TempFolder, LogsFolder, ExportsFolder, Path.Combine(TempFolder, "TextProcessing"), Path.Combine(TempFolder, "ImageProcessing"), Path.Combine(ExportsFolder, "ImagePrompts"), Path.Combine(ExportsFolder, "PDF") })
                Directory.CreateDirectory(path);
        }

        public void EnsureProjectDirectories(string projectFolder)
        {
            foreach (var path in new[] { projectFolder, Path.Combine(projectFolder, "Panels"), Path.Combine(projectFolder, "Renders"), Path.Combine(projectFolder, "EditedRenders"), Path.Combine(projectFolder, "PDF"), Path.Combine(projectFolder, "Logs") })
                Directory.CreateDirectory(path);
        }
    }
}
