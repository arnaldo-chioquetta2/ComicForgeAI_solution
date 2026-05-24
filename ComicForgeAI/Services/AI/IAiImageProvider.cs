using System.Threading;
using System.Threading.Tasks;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services.AI
{
    public interface IAiImageProvider
    {
        Task<AiImageResponse> GenerateImageAsync(AiImageRequest request, CancellationToken cancellationToken = default);
        Task<AiImageAnalysisResponse> AnalyzeImageAsync(AiImageAnalysisRequest request, CancellationToken cancellationToken = default);
    }
}
