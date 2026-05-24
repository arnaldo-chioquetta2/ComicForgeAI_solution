namespace ComicForgeAI.Forms
{
    partial class FrmPromptPaths
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtGenerator, txtReviewer;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            var table = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Fill, ColumnCount = 3, RowCount = 3, Padding = new System.Windows.Forms.Padding(12) };
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160)); table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100)); table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100));
            txtGenerator = new System.Windows.Forms.TextBox { Dock = System.Windows.Forms.DockStyle.Fill }; txtReviewer = new System.Windows.Forms.TextBox { Dock = System.Windows.Forms.DockStyle.Fill };
            var b1 = new System.Windows.Forms.Button { Text = "Procurar..." }; b1.Click += BrowseGenerator; var b2 = new System.Windows.Forms.Button { Text = "Procurar..." }; b2.Click += BrowseReviewer;
            table.Controls.Add(new System.Windows.Forms.Label { Text = "Prompt gerador", Dock = System.Windows.Forms.DockStyle.Fill }, 0, 0); table.Controls.Add(txtGenerator, 1, 0); table.Controls.Add(b1, 2, 0);
            table.Controls.Add(new System.Windows.Forms.Label { Text = "Prompt revisor", Dock = System.Windows.Forms.DockStyle.Fill }, 0, 1); table.Controls.Add(txtReviewer, 1, 1); table.Controls.Add(b2, 2, 1);
            var ok = new System.Windows.Forms.Button { Text = "Salvar", Dock = System.Windows.Forms.DockStyle.Right, Width = 100 }; ok.Click += Ok_Click; table.Controls.Add(ok, 1, 2);
            Controls.Add(table); Text = "Prompts externos"; Width = 720; Height = 180; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        }
    }
}
