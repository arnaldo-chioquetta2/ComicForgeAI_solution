using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services.AI
{
    public class GeminiTextProvider : AiProviderBase, IAiTextProvider
    {
        public GeminiTextProvider(HttpClient httpClient, AppSettings settings, LogService log) : base(httpClient, settings, log) { }
        public Task<AiTextResponse> GenerateTextAsync(AiTextRequest request, CancellationToken cancellationToken = default)
        {
            RequireKey(_settings.GeminiApiKey, "Gemini");
            var model = string.IsNullOrWhiteSpace(request.Model) ? _settings.GeminiTextModel : request.Model;
            var payload = new { contents = new[] { new { parts = new[] { new { text = request.SystemPrompt + "\r\n\r\n" + request.UserPrompt } } } } };
            return PostTextAsync($"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={_settings.GeminiApiKey}", "", payload, "candidates[0].content.parts[0].text", cancellationToken);
        }
    }
}
