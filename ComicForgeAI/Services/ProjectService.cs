using System;
using System.IO;
using System.IO.Compression;
using Newtonsoft.Json;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services
{
    public class ProjectService
    {
        private readonly DirectoryService _directories;
        private readonly LogService _log;
        public ProjectService(DirectoryService directories, LogService log) { _directories = directories; _log = log; }
        public ComicProject CreateNewProject(string name)
        {
            var safe = Helpers.FileHelper.SanitizeFileName(name);
            var folder = Path.Combine(_directories.ProjectsFolder, safe);
            _directories.EnsureProjectDirectories(folder);
            var p = new ComicProject { ProjectName = safe, ProjectFolder = folder };
            SaveProject(p); _log.ProjectLogFolder = Path.Combine(folder, "Logs"); _log.Info("Projeto criado: " + safe); return p;
        }
        public void SaveProject(ComicProject project)
        {
            project.UpdatedAt = DateTime.Now; _directories.EnsureProjectDirectories(project.ProjectFolder);
            File.WriteAllText(Path.Combine(project.ProjectFolder, "project.json"), JsonConvert.SerializeObject(project, Formatting.Indented));
            File.WriteAllText(Path.Combine(project.ProjectFolder, "original_text.txt"), project.OriginalText ?? "");
            File.WriteAllText(Path.Combine(project.ProjectFolder, "generated_story.json"), project.FinalAdaptedStory ?? "");
            File.WriteAllText(Path.Combine(project.ProjectFolder, "review_history.json"), JsonConvert.SerializeObject(project.ReviewIterations, Formatting.Indented));
            File.WriteAllText(Path.Combine(project.ProjectFolder, "characters.json"), JsonConvert.SerializeObject(project.Characters, Formatting.Indented));
            File.WriteAllText(Path.Combine(project.ProjectFolder, "image_prompts.json"), JsonConvert.SerializeObject(project.ImagePrompts, Formatting.Indented));
            File.WriteAllText(Path.Combine(project.ProjectFolder, "pages.json"), JsonConvert.SerializeObject(project.Pages, Formatting.Indented));
        }
        public ComicProject LoadProject(string projectJsonPath)
        {
            var p = JsonConvert.DeserializeObject<ComicProject>(File.ReadAllText(projectJsonPath));
            var originalTextPath = Path.Combine(p.ProjectFolder, "original_text.txt");
            if (File.Exists(originalTextPath))
            {
                p.OriginalText = File.ReadAllText(originalTextPath);
            }
            _log.ProjectLogFolder = Path.Combine(p.ProjectFolder, "Logs"); _log.Info("Projeto carregado: " + p.ProjectName); return p;
        }
        public void ExportProjectBackup(ComicProject project, string destinationZipPath)
        {
            SaveProject(project); if (File.Exists(destinationZipPath)) File.Delete(destinationZipPath);
            ZipFile.CreateFromDirectory(project.ProjectFolder, destinationZipPath); _log.Info("Backup exportado: " + destinationZipPath);
        }
    }
}
