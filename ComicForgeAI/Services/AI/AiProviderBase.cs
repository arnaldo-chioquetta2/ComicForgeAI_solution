using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services.AI
{
    public abstract class AiProviderBase
    {
        protected readonly HttpClient _httpClient;
        protected readonly AppSettings _settings;
        protected readonly LogService _log;
        protected AiProviderBase(HttpClient httpClient, AppSettings settings, LogService log) { _httpClient = httpClient; _settings = settings; _log = log; }
        protected void RequireKey(string key, string provider) { if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("Chave de API ausente para " + provider + "."); }
        protected async Task<AiTextResponse> PostTextAsync(string url, string apiKey, object payload, string textJsonPath, CancellationToken token)
        {
            if (!string.IsNullOrWhiteSpace(apiKey)) RequireKey(apiKey, url);
            _log.Info("Chamando API de texto: " + url);
            _log.Info("API request resumido:\r\n" + BuildPayloadSummary(url, payload));

            const int maxRetries = 4;
            for (var attempt = 0; attempt <= maxRetries; attempt++)
            {
                using (var req = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    if (!string.IsNullOrWhiteSpace(apiKey)) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    req.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                    HttpResponseMessage resp = null;
                    string raw = null;
                    try
                    {
                        resp = await _httpClient.SendAsync(req, token);
                        raw = await resp.Content.ReadAsStringAsync();
                        _log.Info($"API response resumido: status={(int)resp.StatusCode}; sucesso={resp.IsSuccessStatusCode}; tamanho={raw?.Length ?? 0}; preview={Preview(raw, 500)}");
                    }
                    catch (TaskCanceledException) when (token.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        if (attempt >= maxRetries)
                            return new AiTextResponse { Success = false, RawResponse = raw ?? "", ErrorMessage = "Falha HTTP: " + ex.Message };

                        var delay = ComputeRetryDelaySeconds(null, attempt);
                        _log.Warn($"Falha ao chamar API (tentativa {attempt + 1}/{maxRetries + 1}). Aguardando {delay}s e tentando novamente. Erro: {ex.Message}");
                        await Task.Delay(TimeSpan.FromSeconds(delay), token);
                        continue;
                    }
                    if (resp.IsSuccessStatusCode)
                    {
                        resp.Dispose();
                        return new AiTextResponse { Success = true, RawResponse = raw, Text = ExtractString(raw, textJsonPath) ?? raw };
                    }

                    if (IsRetryableStatus(resp.StatusCode) && attempt < maxRetries)
                    {
                        var delay = ComputeRetryDelaySeconds(resp, attempt);
                        resp.Dispose();
                        _log.Warn($"Falha HTTP {(int)resp.StatusCode} (tentativa {attempt + 1}/{maxRetries + 1}). Aguardando {delay}s e tentando novamente.");
                        await Task.Delay(TimeSpan.FromSeconds(delay), token);
                        continue;
                    }

                    resp.Dispose();
                    return new AiTextResponse { Success = false, RawResponse = raw, ErrorMessage = "Falha HTTP: " + (int)resp.StatusCode };
                }
            }

            return new AiTextResponse { Success = false, RawResponse = "", ErrorMessage = "Falha HTTP: tentativas esgotadas" };
        }

        private static bool IsRetryableStatus(HttpStatusCode statusCode)
        {
            return statusCode == (HttpStatusCode)429
                || statusCode == HttpStatusCode.RequestTimeout
                || statusCode == HttpStatusCode.BadGateway
                || statusCode == HttpStatusCode.ServiceUnavailable
                || statusCode == HttpStatusCode.GatewayTimeout
                || statusCode == HttpStatusCode.InternalServerError;
        }

        private static int ComputeRetryDelaySeconds(HttpResponseMessage resp, int attempt)
        {
            var retryAfter = resp?.Headers?.RetryAfter;
            if (retryAfter != null)
            {
                if (retryAfter.Delta.HasValue)
                    return ClampDelaySeconds((int)Math.Ceiling(retryAfter.Delta.Value.TotalSeconds));

                if (retryAfter.Date.HasValue)
                {
                    var seconds = (int)Math.Ceiling((retryAfter.Date.Value - DateTimeOffset.UtcNow).TotalSeconds);
                    return ClampDelaySeconds(seconds);
                }
            }

            // Exponential backoff: 2, 4, 8, 16, 32...
            var exp = (int)Math.Pow(2, Math.Max(1, attempt + 1));
            return ClampDelaySeconds(exp);
        }

        private static int ClampDelaySeconds(int seconds)
        {
            if (seconds < 1) return 1;
            if (seconds > 120) return 120;
            return seconds;
        }
        protected static string ExtractString(string json, string path)
        {
            try { return Newtonsoft.Json.Linq.JObject.Parse(json).SelectToken(path)?.ToString(); } catch { return null; }
        }

        private static string BuildPayloadSummary(string url, object payload)
        {
            var root = new JObject
            {
                ["method"] = "POST",
                ["url"] = url,
                ["payload"] = SummarizeToken(JToken.FromObject(payload), "")
            };
            return root.ToString(Formatting.Indented);
        }

        private static JToken SummarizeToken(JToken token, string name)
        {
            if (token == null) return JValue.CreateNull();

            if (token.Type == JTokenType.Object)
            {
                var obj = new JObject();
                foreach (var prop in ((JObject)token).Properties())
                    obj[prop.Name] = SummarizeToken(prop.Value, prop.Name);
                return obj;
            }

            if (token.Type == JTokenType.Array)
            {
                var arr = new JArray();
                foreach (var item in (JArray)token)
                    arr.Add(SummarizeToken(item, name));
                return arr;
            }

            if (token.Type == JTokenType.String)
            {
                var value = token.Value<string>() ?? "";
                if (IsSensitiveField(name)) return "***";
                if (IsLongTextField(name))
                {
                    return new JObject
                    {
                        ["length"] = value.Length,
                        ["preview"] = Preview(value, 500)
                    };
                }
                return value.Length > 500 ? Preview(value, 500) : value;
            }

            return token.DeepClone();
        }

        private static bool IsSensitiveField(string name)
        {
            name = (name ?? "").ToLowerInvariant();
            return name.Contains("key") || name.Contains("token") || name.Contains("authorization") || name.Contains("secret");
        }

        private static bool IsLongTextField(string name)
        {
            name = (name ?? "").ToLowerInvariant();
            return name == "content" || name == "text" || name == "prompt" || name.EndsWith("prompt");
        }

        private static string Preview(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return "";
            value = value.Replace("\r", "\\r").Replace("\n", "\\n");
            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }
    }
}
