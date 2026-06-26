using System.Text;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace TimTroProMaxApplication.Services;

public sealed class ListingSearchFilters
{
    public string? Province { get; set; }
    public string? Ward { get; set; }
    public decimal? PriceMinVnd { get; set; }
    public decimal? PriceMaxVnd { get; set; }
    public decimal? AreaMinM2 { get; set; }
    public decimal? AreaMaxM2 { get; set; }
    public List<string> Amenities { get; set; } = new();
}

public class ListingSearchService
{
    private readonly TimTroProMaxContext _db;
    public ListingSearchService(TimTroProMaxContext db) => _db = db;

    public async Task<List<Listing>> SearchAsync(ListingSearchFilters f, int take = 10, CancellationToken ct = default)
    {
        var q = _db.Listings
            .AsNoTracking()
            .Include(l => l.Province)
            .Include(l => l.Ward)
            .Include(l => l.Amenities)
            .Include(l => l.ListingImages)
            .Where(l => l.Status == "approved");

        if (!string.IsNullOrWhiteSpace(f.Province))
        {
            var province = f.Province.Trim().ToLower();
            q = q.Where(l => l.Province != null && l.Province.Name.ToLower().Contains(province));
        }

        if (!string.IsNullOrWhiteSpace(f.Ward))
        {
            var ward = f.Ward.Trim().ToLower();
            q = q.Where(l => l.Ward != null && l.Ward.Name.ToLower().Contains(ward));
        }

        if (f.PriceMinVnd.HasValue) q = q.Where(l => l.Price >= f.PriceMinVnd.Value);
        if (f.PriceMaxVnd.HasValue) q = q.Where(l => l.Price <= f.PriceMaxVnd.Value);

        if (f.AreaMinM2.HasValue) q = q.Where(l => l.AreaM2 >= f.AreaMinM2.Value);
        if (f.AreaMaxM2.HasValue) q = q.Where(l => l.AreaM2 <= f.AreaMaxM2.Value);

        // Yêu cầu đầy đủ tất cả tiện nghi (AND)
        if (f.Amenities != null && f.Amenities.Count > 0)
        {
            var tokens = f.Amenities
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim().ToLower())
                .Distinct()
                .ToList();

            foreach (var token in tokens)
            {
                q = q.Where(l => l.Amenities.Any(a =>
                    a.Name.ToLower().Contains(token) || a.Code.ToLower() == token));
            }
        }

        q = q
            .OrderByDescending(l => l.IsVip)
            .ThenByDescending(l => l.IsHot)
            .ThenByDescending(l => l.Priority)
            .ThenByDescending(l => l.CreatedAt);

        return await q.Take(take).ToListAsync(ct);
    }

    public static string BuildResultsText(IEnumerable<Listing> listings)
    {
        var sb = new StringBuilder();
        var list = listings.ToList();
        if (list.Count == 0)
        {
            return "Không tìm thấy kết quả phù hợp với tiêu chí. Vui lòng điều chỉnh vị trí/giá/diện tích/tiện nghi và thử lại.";
        }

        sb.AppendLine($"Tìm thấy {list.Count} tin phù hợp:");
        foreach (var l in list.Take(5))
        {
            var priceTr = (l.Price / 1_000_000m).ToString("0.##");
            var addr = string.Join(", ", new[] { l.StreetAddress, l.Ward?.Name, l.Province?.Name }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
            var amenities = l.Amenities != null && l.Amenities.Count > 0
                ? string.Join(", ", l.Amenities.Select(a => a.Name).Take(5))
                : "—";
            var link = $"/Detail/{l.ListingId}";

            sb.AppendLine($"- {l.Title} — Giá: {priceTr} triệu/tháng — {l.AreaM2:0.#} m² — Đ/c: {addr} — Tiện nghi: {amenities} — Link: {link}");
        }
        if (list.Count > 5)
            sb.AppendLine($"... và {list.Count - 5} tin khác. Hãy điều chỉnh tiêu chí để xem thêm.");

        return sb.ToString();
    }
}