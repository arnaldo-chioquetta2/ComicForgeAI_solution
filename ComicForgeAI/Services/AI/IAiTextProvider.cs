using System.Threading;
using System.Threading.Tasks;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services.AI
{
    public interface IAiTextProvider { Task<AiTextResponse> GenerateTextAsync(AiTextRequest request, CancellationToken cancellationToken = default); }
}
