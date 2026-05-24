using System;
using System.Net.Http;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services.AI
{
    public class AiProviderFactory
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly AppSettings _settings;
        private readonly LogService _log;
        public AiProviderFactory(AppSettings settings, LogService log) { _settings = settings; _log = log; }
        public IAiTextProvider CreateTextProvider(string providerName)
        {
            switch ((providerName ?? "").Trim().ToLowerInvariant())
            {
                case "openai": case "gpt": return new OpenAiTextProvider(_httpClient, _settings, _log);
                case "gemini": return new GeminiTextProvider(_httpClient, _settings, _log);
                case "grog": case "groq": return new GrogTextProvider(_httpClient, _settings, _log);
                case "mixtral": return new MixtralTextProvider(_httpClient, _settings, _log);
                default: throw new InvalidOperationException("Provedor de texto não configurado: " + providerName);
            }
        }
        public IAiImageProvider CreateImageProvider(string providerName)
        {
            switch ((providerName ?? "").Trim().ToLowerInvariant())
            {
                case "openai": case "gpt": return new OpenAiImageProvider(_httpClient, _settings, _log);
                case "gemini": return new GeminiImageProvider(_httpClient, _settings, _log);
                default: throw new InvalidOperationException("Provedor de imagem não configurado: " + providerName);
            }
        }
    }
}
