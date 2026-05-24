using ComicForgeAI.Models;
using ComicForgeAI.Helpers;
using ComicForgeAI.Services;
using ComicForgeAI.Services.AI;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ComicForgeAI.Forms
{
    public partial class FrmMain : Form
    {
        private readonly DirectoryService _dirs = new DirectoryService();
        private readonly LogService _log;
        private readonly IniFileService _ini;
        private readonly ProjectService _projects;
        private AppSettings _settings;
        private ComicProject _project;
        private CancellationTokenSource _cts;
        private readonly StringBuilder _processingSummary = new StringBuilder();
        private readonly Stopwatch _activityStopwatch = new Stopwatch();
        private readonly System.Windows.Forms.Timer _activityTimer = new System.Windows.Forms.Timer();
        private string _currentActivity = "Pronto";
        private bool _generationRunning;

        public FrmMain()
        {
            InitializeComponent();
            FontScaleHelper.Apply(this);
            _dirs.EnsureApplicationDirectories();
            _log = new LogService(_dirs.LogsFolder);
            _log.LineWritten += AppendVisualLog;
            _ini = new IniFileService(Path.Combine(_dirs.ConfigFolder, "config.ini"));
            _settings = _ini.LoadSettings();
            _projects = new ProjectService(_dirs, _log);
            _activityTimer.Interval = 1000;
            _activityTimer.Tick += (s, e) => UpdateActivityTimer();
            UpdateFooter();
        }

        private void NewProject_Click(object sender, EventArgs e)
        {
            SaveCurrentProjectFromUi();
            var name = PromptProjectName();
            if (string.IsNullOrWhiteSpace(name)) return;
            _project = _projects.CreateNewProject(name);
            txtOriginal.Text = "";
            BindAll();
        }

        private void OpenProject_Click(object sender, EventArgs e)
        {
            SaveCurrentProjectFromUi();
            using (var d = new OpenFileDialog { Filter = "ComicForgeAI project|project.json", InitialDirectory = _dirs.ProjectsFolder })
                if (d.ShowDialog(this) == DialogResult.OK) { _project = _projects.LoadProject(d.FileName); BindAll(); }
        }

        private void SaveProject_Click(object sender, EventArgs e)
        {
            if (!RequireProject()) return;
            SaveCurrentProjectFromUi();
            SetStatus("Projeto salvo.");
        }

        private void Settings_Click(object sender, EventArgs e)
        {
            using (var f = new FrmSettings(_settings))
                if (f.ShowDialog(this) == DialogResult.OK) { _settings = f.Settings; _ini.SaveSettings(_settings); UpdateFooter(); }
        }

        private void Prompts_Click(object sender, EventArgs e)
        {
            using (var f = new FrmPromptPaths(_settings))
                if (f.ShowDialog(this) == DialogResult.OK) { _settings = f.Settings; _ini.SaveSettings(_settings); }
        }

        private async void Generate_Click(object sender, EventArgs e)
        {
            if (!RequireProject()) return;
            _project.OriginalText = txtOriginal.Text;
            if (string.IsNullOrWhiteSpace(_project.OriginalText)) { MessageBox.Show("Informe o texto original."); return; }
            try
            {
                _generationRunning = true;
                ResetProcessingSummary();
                progress.Value = 10; SetStatus("Gerando e revisando...");
                _cts = new CancellationTokenSource();
                var factory = new AiProviderFactory(_settings, _log);
                var orchestrator = new ComicGenerationOrchestrator(_log);
                var reviewer = _settings.VerifyResponse ? factory.CreateTextProvider(_settings.ReviewProvider) : null;
                var result = await orchestrator.GenerateAndReviewAsync(_project, _settings, factory.CreateTextProvider(_settings.TextGenerationProvider), reviewer, _cts.Token);
                txtGenerated.Text = result.FinalText;
                _projects.SaveProject(_project);
                BindAll();
                progress.Value = 100;
                SetStatus(result.Approved ? "Aprovado pelo revisor." : "Limite atingido. Resultado salvo para edição manual.");
                SetActivity("Finalizado", Color.SeaGreen);
            }
            catch (Exception ex) { SetActivity("Erro", Color.Firebrick); _log.Error("Falha na geração.", ex); MessageBox.Show(ex.Message, "Falha na geração"); progress.Value = 0; SetStatus("Falhou."); }
            finally { _generationRunning = false; }
        }

        private void Cancel_Click(object sender, EventArgs e) { _cts?.Cancel(); SetStatus("Cancelamento solicitado."); }
        private void ExportPrompts_Click(object sender, EventArgs e)
        {
            if (!RequireProject()) return;
            using (var d = new SaveFileDialog { Filter = "TXT|*.txt|JSON|*.json", FileName = _project.ProjectName + "_prompts.txt" })
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    var svc = new ImagePromptExportService();
                    if (Path.GetExtension(d.FileName).ToLower() == ".json") svc.ExportToJson(_project.ImagePrompts, d.FileName); else svc.ExportToTxt(_project.ImagePrompts, d.FileName);
                    SetStatus("Prompts exportados.");
                }
        }
        private void ExportPdf_Click(object sender, EventArgs e)
        {
            if (!RequireProject()) return;
            using (var d = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = _project.ProjectName + ".pdf", InitialDirectory = Path.Combine(_project.ProjectFolder, "PDF") })
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    new PdfExportService().ExportComicToPdf(_project, d.FileName, new PdfExportOptions());
                    SetStatus("PDF gerado.");
                }
        }
        private void BindAll()
        {
            if (_project == null) return;
            txtOriginal.Text = _project.OriginalText;
            txtGenerated.Text = _project.FinalAdaptedStory;
            gridCharacters.DataSource = null; gridCharacters.DataSource = _project.Characters;
            SelectFirstDataGridRow(gridCharacters);
            gridPrompts.DataSource = null; gridPrompts.DataSource = _project.ImagePrompts;
            SelectFirstDataGridRow(gridPrompts);
            gridPanels.Rows.Clear();
            foreach (var p in _project.Pages) foreach (var panel in p.Panels) gridPanels.Rows.Add(panel.PageNumber, panel.PanelNumber, panel.SceneDescription, string.Join(", ", panel.Characters), panel.Dialogue, panel.Narration, panel.ImagePrompt, panel.ImageStatus);
            SelectFirstDataGridRow(gridPanels);
            UpdateFooter();
        }
        private void SelectFirstDataGridRow(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0) return;
            grid.ClearSelection();
            var firstRow = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => !r.IsNewRow);
            if (firstRow == null) return;
            firstRow.Selected = true;
            grid.CurrentCell = firstRow.Cells[0];
        }
        private bool RequireProject() { if (_project != null) return true; MessageBox.Show("Crie ou abra um projeto primeiro."); return false; }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveCurrentProjectFromUi();
            base.OnFormClosing(e);
        }
        private void SaveCurrentProjectFromUi()
        {
            if (_project == null || txtOriginal == null || txtOriginal.IsDisposed) return;
            _project.OriginalText = txtOriginal.Text;
            _projects.SaveProject(_project);
        }
        private void UpdateFooter() { lblProvider.Text = "Provedor: " + (_settings?.TextGenerationProvider ?? "-"); lblProject.Text = "Projeto: " + (_project?.ProjectName ?? "-"); }
        private void SetStatus(string text)
        {
            lblStatus.Text = text;
            SetCurrentStep(text);
            _log.Info(text);
            UpdateFooter();
        }
        private void SetCurrentStep(string text)
        {
            if (txtCurrentStep == null || txtCurrentStep.IsDisposed) return;
            if (txtCurrentStep.InvokeRequired)
            {
                txtCurrentStep.BeginInvoke(new Action<string>(SetCurrentStep), text);
                return;
            }
            AppendProcessingSummary(text);
        }
        private void AppendVisualLog(string line)
        {
            if (txtLog == null || txtLog.IsDisposed) return;
            if (txtLog.InvokeRequired)
            {
                txtLog.BeginInvoke(new Action<string>(AppendVisualLog), line);
                return;
            }
            txtLog.AppendText(line);
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
            AppendProcessingLogSummary(line);
        }
        private void ResetProcessingSummary()
        {
            _processingSummary.Clear();
            SetActivity("Gerando", Color.RoyalBlue);
            RefreshProcessingSummary();
        }
        private void AppendProcessingSummary(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            _processingSummary.AppendLine(DateTime.Now.ToString("HH:mm:ss") + " - " + text.Trim());
            RefreshProcessingSummary();
        }
        private void AppendProcessingLogSummary(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;

            var message = ExtractLogMessage(line);
            UpdateActivityFromLogMessage(message);
            if (message.IndexOf("Iniciando iteração", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Prompt enviado ao gerador", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Resposta do gerador", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Prompt enviado ao verificador", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Resposta do verificador", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Resultado da verificação", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("verificador de personagens", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("validação de personagens", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Chamando API de texto", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("API request resumido", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("API response resumido", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Tempo da etapa", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("estrutur", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Tempo total", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Extraindo personagens", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Personagens extraídos", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Páginas extraídas", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Prompts de imagem extraídos", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Falha HTTP", StringComparison.OrdinalIgnoreCase) >= 0
                || message.IndexOf("Aguardando", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                AppendProcessingSummary(ShortenProcessingMessage(message));
            }
        }
        private string ExtractLogMessage(string line)
        {
            var marker = "] ";
            var index = line.IndexOf(marker, StringComparison.Ordinal);
            return index >= 0 ? line.Substring(index + marker.Length).Trim() : line.Trim();
        }
        private string ShortenProcessingMessage(string message)
        {
            message = message.Replace("\r", " ").Replace("\n", " ").Trim();
            if (message.Length <= 180) return message;
            return message.Substring(0, 177) + "...";
        }
        private void RefreshProcessingSummary()
        {
            if (txtCurrentStep == null || txtCurrentStep.IsDisposed) return;
            var text = _processingSummary.Length == 0 ? "Pronto" : _processingSummary.ToString();
            txtCurrentStep.Text = "Processamento:\r\n" + text;
            txtCurrentStep.SelectionStart = txtCurrentStep.TextLength;
            txtCurrentStep.ScrollToCaret();
        }
        private void UpdateActivityFromLogMessage(string message)
        {
            if (message.IndexOf("Falha", StringComparison.OrdinalIgnoreCase) >= 0 || message.IndexOf("ERROR", StringComparison.OrdinalIgnoreCase) >= 0)
                SetActivity("Erro", Color.Firebrick);
            else if (message.IndexOf("personagens", StringComparison.OrdinalIgnoreCase) >= 0)
                SetActivity("Personagens", Color.DarkViolet);
            else if (message.IndexOf("estrutura", StringComparison.OrdinalIgnoreCase) >= 0)
                SetActivity("Estruturando", Color.DarkOrange);
            else if (message.IndexOf("verificador", StringComparison.OrdinalIgnoreCase) >= 0 || message.IndexOf("verificação", StringComparison.OrdinalIgnoreCase) >= 0)
                SetActivity("Revisando", Color.Teal);
            else if (message.IndexOf("gerador", StringComparison.OrdinalIgnoreCase) >= 0 || message.IndexOf("Chamando API", StringComparison.OrdinalIgnoreCase) >= 0)
                SetActivity("Gerando", Color.RoyalBlue);
            else if (!_generationRunning && (message.IndexOf("Aprovado", StringComparison.OrdinalIgnoreCase) >= 0 || message.IndexOf("Limite atingido", StringComparison.OrdinalIgnoreCase) >= 0))
                SetActivity("Finalizado", Color.SeaGreen);
        }
        private void SetActivity(string activity, Color color)
        {
            if (btnActivity == null || btnActivity.IsDisposed) return;
            if (btnActivity.InvokeRequired)
            {
                btnActivity.BeginInvoke(new Action<string, Color>(SetActivity), activity, color);
                return;
            }
            if (_currentActivity != activity)
            {
                _currentActivity = activity;
                _activityStopwatch.Restart();
                _activityTimer.Start();
            }
            btnActivity.Text = activity;
            btnActivity.BackColor = color;
            UpdateActivityTimer();
        }
        private void UpdateActivityTimer()
        {
            if (lblActivityTimer == null || lblActivityTimer.IsDisposed) return;
            if (lblActivityTimer.InvokeRequired)
            {
                lblActivityTimer.BeginInvoke(new Action(UpdateActivityTimer));
                return;
            }
            var elapsed = _activityStopwatch.IsRunning ? _activityStopwatch.Elapsed : TimeSpan.Zero;
            lblActivityTimer.Text = elapsed.TotalHours >= 1 ? elapsed.ToString(@"hh\:mm\:ss") : elapsed.ToString(@"mm\:ss");
        }
        private string PromptProjectName()
        {
            using (var f = new Form { Text = "Novo projeto", Width = 420, Height = 145, StartPosition = FormStartPosition.CenterParent })
            {
                var text = new TextBox { Left = 12, Top = 12, Width = 380, Text = "MinhaHQ" };
                var ok = new Button { Text = "Criar", Left = 210, Top = 45, Width = 85, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Cancelar", Left = 305, Top = 45, Width = 85, DialogResult = DialogResult.Cancel };
                f.Controls.Add(text); f.Controls.Add(ok); f.Controls.Add(cancel); f.AcceptButton = ok; f.CancelButton = cancel;
                FontScaleHelper.Apply(f);
                return f.ShowDialog(this) == DialogResult.OK ? text.Text : "";
            }
        }
    }
}
