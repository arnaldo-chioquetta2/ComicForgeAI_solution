using System;
using System.Windows.Forms;
using ComicForgeAI.Forms;
using ComicForgeAI.Services;

namespace ComicForgeAI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var directories = new DirectoryService();
            directories.EnsureApplicationDirectories();

            var log = new LogService(directories.LogsFolder);
            log.Info("ComicForgeAI iniciado.");

            Application.Run(new FrmMain());
        }
    }
}
