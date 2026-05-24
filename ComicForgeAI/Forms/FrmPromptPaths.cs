using System;
using System.IO;
using System.Windows.Forms;
using ComicForgeAI.Helpers;
using ComicForgeAI.Models;

namespace ComicForgeAI.Forms
{
    public partial class FrmPromptPaths : Form
    {
        public AppSettings Settings { get; private set; }
        public FrmPromptPaths(AppSettings settings) { Settings = settings; InitializeComponent(); FontScaleHelper.Apply(this); txtGenerator.Text = settings.GeneratorPromptPath; txtReviewer.Text = settings.ReviewerPromptPath; }
        private void BrowseGenerator(object sender, EventArgs e) => Browse(txtGenerator);
        private void BrowseReviewer(object sender, EventArgs e) => Browse(txtReviewer);
        private void Browse(TextBox target) { using (var d = new OpenFileDialog { Filter = "Text files|*.txt;*.md;*.prompt|All files|*.*" }) if (d.ShowDialog(this) == DialogResult.OK) target.Text = d.FileName; }
        private void Ok_Click(object sender, EventArgs e)
        {
            if (!File.Exists(txtGenerator.Text) || !File.Exists(txtReviewer.Text)) { MessageBox.Show("Informe arquivos de prompt existentes."); return; }
            Settings.GeneratorPromptPath = txtGenerator.Text; Settings.ReviewerPromptPath = txtReviewer.Text; DialogResult = DialogResult.OK;
        }
    }
}
