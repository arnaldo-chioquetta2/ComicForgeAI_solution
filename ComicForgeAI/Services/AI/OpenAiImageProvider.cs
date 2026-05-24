using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services.AI
{
    public class OpenAiImageProvider : AiProviderBase, IAiImageProvider
    {
        public OpenAiImageProvider(HttpClient httpClient, AppSettings settings, LogService log) : base(httpClient, settings, log) { }
        public Task<AiImageResponse> GenerateImageAsync(AiImageRequest request, CancellationToken cancellationToken = default) { RequireKey(_settings.OpenAiApiKey, "OpenAI"); return Task.FromResult(new AiImageResponse { Success = false, ErrorMessage = "Endpoint de imagem OpenAI preparado para implementação específica do modelo configurado." }); }
        public Task<AiImageAnalysisResponse> AnalyzeImageAsync(AiImageAnalysisRequest request, CancellationToken cancellationToken = default) { RequireKey(_settings.OpenAiApiKey, "OpenAI"); return Task.FromResult(new AiImageAnalysisResponse { Success = false, ErrorMessage = "Análise de imagem OpenAI preparada para implementação específica." }); }
    }
}
