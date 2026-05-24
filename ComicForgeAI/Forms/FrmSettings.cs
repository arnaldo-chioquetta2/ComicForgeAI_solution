using System;
using System.Windows.Forms;
using ComicForgeAI.Helpers;
using ComicForgeAI.Models;

namespace ComicForgeAI.Forms
{
    public partial class FrmSettings : Form
    {
        public AppSettings Settings { get; private set; }
        public FrmSettings(AppSettings settings) { Settings = settings; InitializeComponent(); FontScaleHelper.Apply(this); LoadValues(); }
        private void LoadValues()
        {
            txtMixtralKey.Text = Settings.MixtralApiKey; txtGeminiKey.Text = Settings.GeminiApiKey; txtOpenAiKey.Text = Settings.OpenAiApiKey; txtGrogKey.Text = Settings.GrogApiKey;
            cbText.Text = Settings.TextGenerationProvider; cbReview.Text = Settings.ReviewProvider; cbImage.Text = Settings.ImageGenerationProvider; cbAnalysis.Text = Settings.ImageAnalysisProvider;
            txtMixtralModel.Text = Settings.MixtralTextModel; txtGeminiTextModel.Text = Settings.GeminiTextModel; txtGeminiImageModel.Text = Settings.GeminiImageModel; txtOpenAiTextModel.Text = Settings.OpenAiTextModel; txtOpenAiImageModel.Text = Settings.OpenAiImageModel; txtGrogModel.Text = Settings.GrogTextModel;
            numIterations.Value = Math.Max(1, Settings.MaxReviewIterations); numPages.Value = Math.Max(0, Settings.DefaultPageCount);
            chkVerifyResponse.Checked = Settings.VerifyResponse; chkUsePages.Checked = Settings.UseUserDefinedPageCount; chkRender.Checked = Settings.RenderImagesInternally; chkPromptOnly.Checked = Settings.ExportImagePromptsOnly;
        }
        private void Ok_Click(object sender, EventArgs e)
        {
            Settings.MixtralApiKey = txtMixtralKey.Text; Settings.GeminiApiKey = txtGeminiKey.Text; Settings.OpenAiApiKey = txtOpenAiKey.Text; Settings.GrogApiKey = txtGrogKey.Text;
            Settings.TextGenerationProvider = cbText.Text; Settings.ReviewProvider = cbReview.Text; Settings.ImageGenerationProvider = cbImage.Text; Settings.ImageAnalysisProvider = cbAnalysis.Text;
            Settings.MixtralTextModel = txtMixtralModel.Text; Settings.GeminiTextModel = txtGeminiTextModel.Text; Settings.GeminiImageModel = txtGeminiImageModel.Text; Settings.OpenAiTextModel = txtOpenAiTextModel.Text; Settings.OpenAiImageModel = txtOpenAiImageModel.Text; Settings.GrogTextModel = txtGrogModel.Text;
            Settings.MaxReviewIterations = (int)numIterations.Value; Settings.VerifyResponse = chkVerifyResponse.Checked; Settings.DefaultPageCount = (int)numPages.Value; Settings.UseUserDefinedPageCount = chkUsePages.Checked; Settings.RenderImagesInternally = chkRender.Checked; Settings.ExportImagePromptsOnly = chkPromptOnly.Checked;
            DialogResult = DialogResult.OK;
        }
    }
}
