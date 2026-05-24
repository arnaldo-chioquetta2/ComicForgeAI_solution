using System;
using System.Collections.Generic;

namespace ComicForgeAI.Models
{
    public class AppSettings
    {
        public string MixtralApiKey { get; set; } = "";
        public string GeminiApiKey { get; set; } = "";
        public string OpenAiApiKey { get; set; } = "";
        public string GrogApiKey { get; set; } = "";
        public string TextGenerationProvider { get; set; } = "Mixtral";
        public string ReviewProvider { get; set; } = "Mixtral";
        public string ImageGenerationProvider { get; set; } = "Gemini";
        public string ImageAnalysisProvider { get; set; } = "Gemini";
        public string MixtralTextModel { get; set; } = "";
        public string GeminiTextModel { get; set; } = "";
        public string GeminiImageModel { get; set; } = "";
        public string OpenAiTextModel { get; set; } = "";
        public string OpenAiImageModel { get; set; } = "";
        public string GrogTextModel { get; set; } = "llama-3.3-70b-versatile";
        public string GeneratorPromptPath { get; set; } = "";
        public string ReviewerPromptPath { get; set; } = "";
        public string DefaultProjectsFolder { get; set; } = "Projects";
        public string DefaultTempFolder { get; set; } = "Temp";
        public string DefaultRenderFolder { get; set; } = "Renders";
        public string DefaultPdfFolder { get; set; } = "PDF";
        public string DefaultLogsFolder { get; set; } = "Logs";
        public int MaxReviewIterations { get; set; } = 10;
        public bool VerifyResponse { get; set; } = true;
        public int DefaultPageCount { get; set; }
        public bool UseUserDefinedPageCount { get; set; } = true;
        public bool RenderImagesInternally { get; set; }
        public bool ExportImagePromptsOnly { get; set; } = true;
    }

    public enum ImageGenerationMode { InternalRendering, PromptExportOnly }
    public enum PanelImageStatus { PendingPrompt, PromptReady, RenderPending, Rendered, Edited, ManuallyAssociated, Approved, Error }

    public class ComicProject
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ProjectName { get; set; } = "";
        public string ProjectFolder { get; set; } = "";
        public string OriginalText { get; set; } = "";
        public string FinalAdaptedStory { get; set; } = "";
        public List<ReviewIteration> ReviewIterations { get; set; } = new List<ReviewIteration>();
        public List<ComicCharacter> Characters { get; set; } = new List<ComicCharacter>();
        public List<ComicPage> Pages { get; set; } = new List<ComicPage>();
        public List<ImagePromptItem> ImagePrompts { get; set; } = new List<ImagePromptItem>();
        public bool RenderImagesInternally { get; set; }
        public bool ExportPromptsOnly { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    public class ComicPage { public int PageNumber { get; set; } public List<ComicPanel> Panels { get; set; } = new List<ComicPanel>(); }
    public class ComicPanel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int PageNumber { get; set; }
        public int PanelNumber { get; set; }
        public string SceneDescription { get; set; } = "";
        public List<string> Characters { get; set; } = new List<string>();
        public string Dialogue { get; set; } = "";
        public string Narration { get; set; } = "";
        public string ImagePrompt { get; set; } = "";
        public PanelImageStatus ImageStatus { get; set; } = PanelImageStatus.PendingPrompt;
        public string RenderedImagePath { get; set; } = "";
        public string FinalImagePath { get; set; } = "";
        public List<RenderVersion> Versions { get; set; } = new List<RenderVersion>();
    }

    public class ComicCharacter
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = "";
        public string Role { get; set; } = "";
        public string PhysicalDescription { get; set; } = "";
        public string Clothing { get; set; } = "";
        public string TypicalExpressions { get; set; } = "";
        public string ApparentAge { get; set; } = "";
        public string VisualStyle { get; set; } = "";
        public string ColorPalette { get; set; } = "";
        public string PersonalityNotes { get; set; } = "";
        public string Observations { get; set; } = "";
        public string ImagePrompt { get; set; } = "";
    }

    public class ImagePromptItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int PageNumber { get; set; }
        public int PanelNumber { get; set; }
        public List<string> Characters { get; set; } = new List<string>();
        public string Prompt { get; set; } = "";
        public PanelImageStatus Status { get; set; } = PanelImageStatus.PromptReady;
        public string AssociatedImagePath { get; set; } = "";
    }

    public class ReviewIteration
    {
        public int IterationNumber { get; set; }
        public string GeneratorPrompt { get; set; } = "";
        public string GeneratorResponse { get; set; } = "";
        public string ReviewerPrompt { get; set; } = "";
        public string ReviewerResponse { get; set; } = "";
        public string Feedback { get; set; } = "";
        public bool Approved { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class AiConversationMessage { public string Role { get; set; } = ""; public string Content { get; set; } = ""; public DateTime CreatedAt { get; set; } = DateTime.Now; }
    public class AiTextRequest { public string SystemPrompt { get; set; } = ""; public string UserPrompt { get; set; } = ""; public string Model { get; set; } = ""; public List<AiConversationMessage> Messages { get; set; } = new List<AiConversationMessage>(); }
    public class AiTextResponse { public bool Success { get; set; } public string Text { get; set; } = ""; public string RawResponse { get; set; } = ""; public string ErrorMessage { get; set; } = ""; }
    public class AiImageRequest { public string Prompt { get; set; } = ""; public string Model { get; set; } = ""; public string OutputPath { get; set; } = ""; }
    public class AiImageResponse { public bool Success { get; set; } public string ImagePath { get; set; } = ""; public string RawResponse { get; set; } = ""; public string ErrorMessage { get; set; } = ""; }
    public class AiImageAnalysisRequest { public string ImagePath { get; set; } = ""; public string Prompt { get; set; } = ""; public string Provider { get; set; } = ""; }
    public class AiImageAnalysisResponse { public bool Success { get; set; } public string AnalysisText { get; set; } = ""; public string ErrorMessage { get; set; } = ""; }
    public class RenderVersion { public int VersionNumber { get; set; } public string ImagePath { get; set; } = ""; public string OriginalPrompt { get; set; } = ""; public string EditInstruction { get; set; } = ""; public DateTime CreatedAt { get; set; } = DateTime.Now; public bool UseInFinalPdf { get; set; } }
    public class PdfExportOptions { public string PaperSize { get; set; } = "A4"; public bool Landscape { get; set; } public int MarginLeft { get; set; } = 40; public int MarginTop { get; set; } = 40; public int MarginRight { get; set; } = 40; public int MarginBottom { get; set; } = 40; public bool IncludeDialogueText { get; set; } = true; public bool IncludePageNumbers { get; set; } = true; }
    public class PdfExportInfo { public string OutputPath { get; set; } = ""; public DateTime CreatedAt { get; set; } = DateTime.Now; }
    public class ComicGenerationRequest { public ComicProject Project { get; set; } public AppSettings Settings { get; set; } public IAiTextProviderBundle Providers { get; set; } }
    public interface IAiTextProviderBundle { Services.AI.IAiTextProvider Generator { get; } Services.AI.IAiTextProvider Reviewer { get; } }
    public class ComicGenerationResult { public bool Success { get; set; } public bool Approved { get; set; } public string FinalText { get; set; } = ""; public string ErrorMessage { get; set; } = ""; public List<ReviewIteration> Iterations { get; set; } = new List<ReviewIteration>(); }
}
