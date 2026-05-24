using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services.AI
{
    public class MixtralTextProvider : AiProviderBase, IAiTextProvider
    {
        public MixtralTextProvider(HttpClient httpClient, AppSettings settings, LogService log) : base(httpClient, settings, log) { }
        public Task<AiTextResponse> GenerateTextAsync(AiTextRequest request, CancellationToken cancellationToken = default)
        {
            var payload = new { model = string.IsNullOrWhiteSpace(request.Model) ? _settings.MixtralTextModel : request.Model, messages = new[] { new { role = "system", content = request.SystemPrompt }, new { role = "user", content = request.UserPrompt } } };
            return PostTextAsync("https://api.mistral.ai/v1/chat/completions", _settings.MixtralApiKey, payload, "choices[0].message.content", cancellationToken);
        }
    }
}
