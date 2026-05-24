using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services.AI
{
    public class GeminiImageProvider : AiProviderBase, IAiImageProvider
    {
        public GeminiImageProvider(HttpClient httpClient, AppSettings settings, LogService log) : base(httpClient, settings, log) { }
        public Task<AiImageResponse> GenerateImageAsync(AiImageRequest request, CancellationToken cancellationToken = default) { RequireKey(_settings.GeminiApiKey, "Gemini"); return Task.FromResult(new AiImageResponse { Success = false, ErrorMessage = "Renderização Gemini preparada. Ajuste endpoint/payload conforme o modelo de imagem contratado." }); }
        public Task<AiImageAnalysisResponse> AnalyzeImageAsync(AiImageAnalysisRequest request, CancellationToken cancellationToken = default) { RequireKey(_settings.GeminiApiKey, "Gemini"); return Task.FromResult(new AiImageAnalysisResponse { Success = false, ErrorMessage = "Análise de imagem Gemini preparada. Ajuste payload multimodal conforme o modelo contratado." }); }
    }
}
