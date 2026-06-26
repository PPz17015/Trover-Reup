using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TimTroProMaxApplication.Services;

namespace TimTroProMaxApplication.Pages.Chatbot;

[IgnoreAntiforgeryToken]
[AllowAnonymous]
public class DeepseekChatModel : PageModel
{
    private readonly DeepseekService _svc;
    private readonly ListingSearchService _search;
    private readonly ILogger<DeepseekChatModel> _logger;
    public DeepseekChatModel(DeepseekService svc, ListingSearchService search, ILogger<DeepseekChatModel> logger)
    {
        _svc = svc; _search = search; _logger = logger;
    }

    public class ChatRequest { public List<ChatTurnDto> Messages { get; set; } = new(); }
    public class ChatTurnDto { public string Role { get; set; } = "user"; public string Content { get; set; } = ""; }

    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            using var reader = new StreamReader(Request.Body);
            var raw = await reader.ReadToEndAsync();
            var req = JsonSerializer.Deserialize<ChatRequest>(raw, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                      ?? new ChatRequest();

            if (req.Messages.Count == 0)
                return new JsonResult(new { success = false, message = "Yêu cầu trống." }) { StatusCode = 400 };

            var latest = req.Messages.LastOrDefault()?.Content?.Trim() ?? "";

            // 1) Cố gắng trích xuất tiêu chí tìm trọ
            var filters = await TryExtractFiltersAsync(latest);
            var hasAnyFilter =
                !string.IsNullOrWhiteSpace(filters.Province) ||
                !string.IsNullOrWhiteSpace(filters.Ward) ||
                filters.PriceMinVnd.HasValue || filters.PriceMaxVnd.HasValue ||
                filters.AreaMinM2.HasValue || filters.AreaMaxM2.HasValue ||
                (filters.Amenities?.Count > 0);

            if (hasAnyFilter)
            {
                var results = await _search.SearchAsync(filters, take: 10, HttpContext.RequestAborted);
                var text = ListingSearchService.BuildResultsText(results);
                return new JsonResult(new { success = true, reply = text });
            }

            // 2) Fallback: Chat bình thường
            var history = req.Messages
                .Where(m => !string.IsNullOrWhiteSpace(m.Content))
                .Select(m =>
                {
                    var role = m.Role?.ToLowerInvariant();
                    if (role == "model") role = "assistant";
                    if (role != "assistant" && role != "system") role = "user";
                    return new ChatTurn(role!, m.Content.Trim());
                });

            var reply = await _svc.ChatAsync(history);
            return new JsonResult(new { success = true, reply });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Deepseek chat error");
            return new JsonResult(new { success = false, message = "Máy chủ đang bận, thử lại sau." }) { StatusCode = 500 };
        }
    }

    private async Task<ListingSearchFilters> TryExtractFiltersAsync(string utterance)
    {
        var system = @"Bạn là bộ trích xuất tiêu chí tìm trọ. Trả về CHỈ JSON theo schema:
{
  ""province"": string|null,        // tên tỉnh/thành nếu có
  ""ward"": string|null,            // tên phường/xã nếu có
  ""priceMinVnd"": number|null,     // giá tối thiểu, đơn vị VND
  ""priceMaxVnd"": number|null,     // giá tối đa, đơn vị VND
  ""areaMinM2"": number|null,       // diện tích tối thiểu (m2)
  ""areaMaxM2"": number|null,       // diện tích tối đa (m2)
  ""amenities"": string[]           // danh sách tiện nghi mong muốn (ví dụ: ""wifi"", ""máy lạnh"", ""nội thất"", ""pet"", ""thang máy"")
}
Quy tắc:
- Chuẩn hóa đơn vị: ""triệu"" => nhân 1_000_000 VND, ""k"" => nhân 1_000 VND.
- Nếu người dùng không nêu rõ, để null.
- Không thêm văn bản nào ngoài JSON.";

        var messages = new[]
        {
            new ChatTurn("system", system),
            new ChatTurn("user", utterance)
        };

        try
        {
            var raw = await _svc.ChatAsync(messages, HttpContext.RequestAborted);
            var jsonText = CleanJson(raw);
            var doc = JsonDocument.Parse(jsonText);

            var f = new ListingSearchFilters
            {
                Province = doc.RootElement.TryGetProperty("province", out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() : null,
                Ward = doc.RootElement.TryGetProperty("ward", out var w) && w.ValueKind == JsonValueKind.String ? w.GetString() : null,
                PriceMinVnd = doc.RootElement.TryGetProperty("priceMinVnd", out var pmin) && pmin.ValueKind == JsonValueKind.Number ? pmin.GetDecimal() : null,
                PriceMaxVnd = doc.RootElement.TryGetProperty("priceMaxVnd", out var pmax) && pmax.ValueKind == JsonValueKind.Number ? pmax.GetDecimal() : null,
                AreaMinM2 = doc.RootElement.TryGetProperty("areaMinM2", out var amin) && amin.ValueKind == JsonValueKind.Number ? amin.GetDecimal() : null,
                AreaMaxM2 = doc.RootElement.TryGetProperty("areaMaxM2", out var amax) && amax.ValueKind == JsonValueKind.Number ? amax.GetDecimal() : null,
                Amenities = doc.RootElement.TryGetProperty("amenities", out var ams) && ams.ValueKind == JsonValueKind.Array
                    ? ams.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!).Where(s => !string.IsNullOrWhiteSpace(s)).ToList()
                    : new List<string>()
            };

            return f;
        }
        catch
        {
            return new ListingSearchFilters();
        }
    }

    private static string CleanJson(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "{}";
        // Cắt bỏ markdown code fences nếu có
        var start = s.IndexOf('{');
        var end = s.LastIndexOf('}');
        if (start >= 0 && end > start) return s.Substring(start, end - start + 1);
        return s;
    }
}