using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace TimTroProMaxApplication.Services;

public record ChatTurn(string Role, string Content);

public class DeepseekService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly string _model;
    private readonly string? _refererBaseUrl;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public DeepseekService(HttpClient http, IConfiguration config, IHttpContextAccessor httpContextAccessor)
    {
        _http = http;
        _http.Timeout = TimeSpan.FromSeconds(120);

        _httpContextAccessor = httpContextAccessor;

        var apiKey = config["Deepseek:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Deepseek API key is not configured (Deepseek:ApiKey).");
        }

        _apiKey = apiKey;

        _baseUrl = config["Deepseek:BaseUrl"] ?? "https://openrouter.ai/api/v1";
        _model = config["Deepseek:Model"] ?? "deepseek/deepseek-r1";
        _refererBaseUrl = config["Api:BaseUrl"]?.TrimEnd('/');
    }

    public async Task<string> ChatAsync(IEnumerable<ChatTurn> history, CancellationToken ct = default)
    {
        var url = $"{_baseUrl}/chat/completions";

        var payload = new
        {
            model = _model,
            messages = history.Select(m => new { role = m.Role, content = m.Content }),
            temperature = 0.7,
            stream = false
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);
        req.Headers.UserAgent.ParseAdd("Trover/1.0");

        var httpContext = _httpContextAccessor.HttpContext;
        var origin = httpContext != null
            ? $"{httpContext.Request.Scheme}://{httpContext.Request.Host}"
            : _refererBaseUrl;

        if (!string.IsNullOrWhiteSpace(origin))
        {
            req.Headers.TryAddWithoutValidation("HTTP-Referer", origin);
        }
        req.Headers.TryAddWithoutValidation("X-Title", "Trover");

        var res = await _http.SendAsync(req, ct);
        var raw = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
        {
            try
            {
                using var errDoc = JsonDocument.Parse(raw);
                var msg = errDoc.RootElement.TryGetProperty("error", out var err)
                    ? (err.TryGetProperty("message", out var em) ? em.GetString() : err.ToString())
                    : raw;
                throw new InvalidOperationException($"Deepseek API error: {msg}");
            }
            catch
            {
                throw new InvalidOperationException($"Deepseek API error: HTTP {(int)res.StatusCode}");
            }
        }

        using var doc = JsonDocument.Parse(raw);
        if (doc.RootElement.TryGetProperty("choices", out var choices)
            && choices.ValueKind == JsonValueKind.Array
            && choices.GetArrayLength() > 0)
        {
            var msgEl = choices[0].GetProperty("message");
            var content = msgEl.TryGetProperty("content", out var c) ? c.GetString() : null;

            content = RemoveThinkTags(content);

            if (!string.IsNullOrWhiteSpace(content))
                return content!;
        }

        return "Xin lỗi, hiện chưa có nội dung trả lời phù hợp.";
    }

    private static string RemoveThinkTags(string? content)
    {
        if (string.IsNullOrWhiteSpace(content)) return content ?? "";
        var cleaned = Regex.Replace(content, "<think>.*?</think>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        return cleaned.Trim();
    }
}

