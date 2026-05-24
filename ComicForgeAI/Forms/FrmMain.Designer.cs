namespace ComicForgeAI.Forms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem mProject, mNew, mOpen, mSave, mSettings, mPrompts, mExportPrompts, mExportPdf, mExit;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Button btnActivity;
        private System.Windows.Forms.Label lblActivityTimer;
        private System.Windows.Forms.FlowLayoutPanel steps;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TextBox txtOriginal, txtGenerated, txtLog, txtCurrentStep;
        private System.Windows.Forms.DataGridView gridCharacters, gridPanels, gridPrompts;
        private System.Windows.Forms.StatusStrip status;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus, lblProvider, lblProject;
        private System.Windows.Forms.ToolStripProgressBar progress;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menu = new System.Windows.Forms.MenuStrip();
            mProject = new System.Windows.Forms.ToolStripMenuItem("Projeto");
            mNew = new System.Windows.Forms.ToolStripMenuItem("Novo projeto", null, NewProject_Click);
            mOpen = new System.Windows.Forms.ToolStripMenuItem("Abrir projeto", null, OpenProject_Click);
            mSave = new System.Windows.Forms.ToolStripMenuItem("Salvar projeto", null, SaveProject_Click);
            mSettings = new System.Windows.Forms.ToolStripMenuItem("Configurações", null, Settings_Click);
            mPrompts = new System.Windows.Forms.ToolStripMenuItem("Prompts externos", null, Prompts_Click);
            mExportPrompts = new System.Windows.Forms.ToolStripMenuItem("Exportar prompts", null, ExportPrompts_Click);
            mExportPdf = new System.Windows.Forms.ToolStripMenuItem("Gerar PDF", null, ExportPdf_Click);
            mExit = new System.Windows.Forms.ToolStripMenuItem("Sair", null, (s,e)=>Close());
            mProject.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mNew, mOpen, mSave, mSettings, mPrompts, mExportPrompts, mExportPdf, mExit });
            menu.Items.Add(mProject);
            split = new System.Windows.Forms.SplitContainer();
            leftPanel = new System.Windows.Forms.Panel();
            btnActivity = new System.Windows.Forms.Button();
            lblActivityTimer = new System.Windows.Forms.Label();
            steps = new System.Windows.Forms.FlowLayoutPanel();
            tabs = new System.Windows.Forms.TabControl();
            txtOriginal = new System.Windows.Forms.TextBox();
            txtGenerated = new System.Windows.Forms.TextBox();
            txtLog = new System.Windows.Forms.TextBox();
            txtCurrentStep = new System.Windows.Forms.TextBox();
            gridCharacters = new System.Windows.Forms.DataGridView();
            gridPanels = new System.Windows.Forms.DataGridView();
            gridPrompts = new System.Windows.Forms.DataGridView();
            status = new System.Windows.Forms.StatusStrip();
            lblStatus = new System.Windows.Forms.ToolStripStatusLabel("Pronto");
            lblProvider = new System.Windows.Forms.ToolStripStatusLabel("Provedor: -");
            lblProject = new System.Windows.Forms.ToolStripStatusLabel("Projeto: -");
            progress = new System.Windows.Forms.ToolStripProgressBar();
            SuspendLayout();
            split.Dock = System.Windows.Forms.DockStyle.Fill; split.SplitterDistance = 250; split.Panel1.Controls.Add(leftPanel); split.Panel2.Controls.Add(tabs);
            leftPanel.Dock = System.Windows.Forms.DockStyle.Fill; leftPanel.Controls.Add(steps); leftPanel.Controls.Add(txtCurrentStep); leftPanel.Controls.Add(lblActivityTimer); leftPanel.Controls.Add(btnActivity);
            btnActivity.Dock = System.Windows.Forms.DockStyle.Top; btnActivity.Height = 42; btnActivity.Text = "Pronto"; btnActivity.Enabled = false; btnActivity.BackColor = System.Drawing.Color.SteelBlue; btnActivity.ForeColor = System.Drawing.Color.White; btnActivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            lblActivityTimer.Dock = System.Windows.Forms.DockStyle.Top; lblActivityTimer.Height = 34; lblActivityTimer.Text = "00:00"; lblActivityTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; lblActivityTimer.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            txtCurrentStep.Dock = System.Windows.Forms.DockStyle.Top; txtCurrentStep.Height = 190; txtCurrentStep.Multiline = true; txtCurrentStep.ReadOnly = true; txtCurrentStep.ScrollBars = System.Windows.Forms.ScrollBars.Vertical; txtCurrentStep.Text = "Processamento:\r\nPronto";
            steps.Dock = System.Windows.Forms.DockStyle.Fill; steps.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            string[] names = { "Projeto", "Texto original", "Prompts externos", "Configurações de IA", "Geração e revisão", "Bíblia de personagens", "Páginas e quadros", "Prompts de imagem", "Renderização", "Edição de imagens", "PDF", "Logs" };
            foreach (var n in names) { var b = new System.Windows.Forms.Button { Text = n, Width = 220, Height = 30 }; b.Click += (s,e)=> tabs.SelectedIndex = System.Math.Min(System.Array.IndexOf(names, ((System.Windows.Forms.Button)s).Text), tabs.TabCount-1); steps.Controls.Add(b); }
            txtOriginal.Multiline = true; txtOriginal.Dock = System.Windows.Forms.DockStyle.Fill; txtOriginal.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtGenerated.Multiline = true; txtGenerated.Dock = System.Windows.Forms.DockStyle.Fill; txtGenerated.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtLog.Multiline = true; txtLog.Dock = System.Windows.Forms.DockStyle.Fill; txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Both; txtLog.ReadOnly = true; txtLog.WordWrap = false;
            var genPanel = new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Fill };
            var btnGenerate = new System.Windows.Forms.Button { Text = "Iniciar geração/revisão", Dock = System.Windows.Forms.DockStyle.Top, Height = 34 }; btnGenerate.Click += Generate_Click;
            var btnCancel = new System.Windows.Forms.Button { Text = "Cancelar", Dock = System.Windows.Forms.DockStyle.Top, Height = 30 }; btnCancel.Click += Cancel_Click;
            genPanel.Controls.Add(txtGenerated); genPanel.Controls.Add(btnCancel); genPanel.Controls.Add(btnGenerate);
            gridCharacters.Dock = System.Windows.Forms.DockStyle.Fill; gridCharacters.AutoGenerateColumns = true; gridCharacters.AllowUserToAddRows = false; gridCharacters.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; gridCharacters.MultiSelect = false;
            gridPrompts.Dock = System.Windows.Forms.DockStyle.Fill; gridPrompts.AutoGenerateColumns = true; gridPrompts.AllowUserToAddRows = false; gridPrompts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; gridPrompts.MultiSelect = false;
            gridPanels.Dock = System.Windows.Forms.DockStyle.Fill; gridPanels.Columns.Add("Page","Página"); gridPanels.Columns.Add("Panel","Quadro"); gridPanels.Columns.Add("Scene","Cena"); gridPanels.Columns.Add("Characters","Personagens"); gridPanels.Columns.Add("Dialogue","Falas"); gridPanels.Columns.Add("Narration","Narração"); gridPanels.Columns.Add("Prompt","Prompt"); gridPanels.Columns.Add("Status","Status");
            tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            void AddPage(string title, System.Windows.Forms.Control control) { var page = new System.Windows.Forms.TabPage(title); page.Controls.Add(control); tabs.TabPages.Add(page); }
            AddPage("Projeto", new System.Windows.Forms.Label { Dock = System.Windows.Forms.DockStyle.Fill, Text = "Use o menu Projeto para criar, abrir, salvar e exportar.", TextAlign = System.Drawing.ContentAlignment.MiddleCenter });
            AddPage("Texto original", txtOriginal);
            AddPage("Prompts externos", new System.Windows.Forms.Label { Dock = System.Windows.Forms.DockStyle.Fill, Text = "Menu Projeto > Prompts externos.", TextAlign = System.Drawing.ContentAlignment.MiddleCenter });
            AddPage("Configurações", new System.Windows.Forms.Label { Dock = System.Windows.Forms.DockStyle.Fill, Text = "Menu Projeto > Configurações.", TextAlign = System.Drawing.ContentAlignment.MiddleCenter });
            AddPage("Geração e revisão", genPanel);
            AddPage("Personagens", gridCharacters);
            AddPage("Páginas e quadros", gridPanels);
            AddPage("Prompts de imagem", gridPrompts);
            AddPage("Renderização", new System.Windows.Forms.Label { Dock = System.Windows.Forms.DockStyle.Fill, Text = "Renderização interna disponível pelos providers de imagem configurados.", TextAlign = System.Drawing.ContentAlignment.MiddleCenter });
            AddPage("Edição de imagens", new System.Windows.Forms.Label { Dock = System.Windows.Forms.DockStyle.Fill, Text = "Use FrmImageEdit para ajustes individuais de imagem.", TextAlign = System.Drawing.ContentAlignment.MiddleCenter });
            AddPage("PDF", new System.Windows.Forms.Label { Dock = System.Windows.Forms.DockStyle.Fill, Text = "Menu Projeto > Gerar PDF.", TextAlign = System.Drawing.ContentAlignment.MiddleCenter });
            AddPage("Logs", txtLog);
            status.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { lblStatus, lblProvider, lblProject, progress });
            Controls.Add(split); Controls.Add(status); Controls.Add(menu); MainMenuStrip = menu;
            Text = "ComicForgeAI"; Width = 1200; Height = 760; WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ResumeLayout(false); PerformLayout();
        }
    }
}
