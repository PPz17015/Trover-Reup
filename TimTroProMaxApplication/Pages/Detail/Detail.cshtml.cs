using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TimTroProMaxApplication.Helpers;

namespace TimTroProMaxApplication.Pages.Detail
{
    public class DetailModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        public DetailModel(TimTroProMaxContext context) => _context = context;

        public Listing? Listing { get; private set; }

        public DateTime? OwnerVipExpiresAt { get; private set; }
        public string? OwnerVipPackageName { get; private set; }

        public string PriceMillions => Listing == null ? "" : (Listing.Price / 1_000_000m).ToString("0.##");
        
        // Hiển thị giá với đơn vị phù hợp
        public string DisplayPriceWithUnit => Listing == null ? "" : PriceDisplayHelper.FormatPriceWithUnit(Listing.Price, Listing.ListingType);
        public string Address =>
            Listing == null
                ? ""
                : string.Join(", ",
                    new[] { Listing.StreetAddress, Listing.Ward?.Name, Listing.Province?.Name }
                        .Where(s => !string.IsNullOrWhiteSpace(s)));

        public long? CurrentUserId { get; private set; }
        public bool IsFavorited { get; private set; }
        public List<LatestItemVM> LatestListingsSidebar { get; private set; } = new();

        public class LatestItemVM
        {
            public long ListingId { get; set; }
            public string Title { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public DateTime CreatedAt { get; set; }
            public string? CoverImage { get; set; }
            public string DisplayPriceMillions => (Price / 1_000_000m).ToString("0.##", CultureInfo.InvariantCulture);
        }

        public async Task<IActionResult> OnGetAsync(long id)
        {
            Listing = await _context.Listings
                .Include(l => l.ListingType)
                .Include(l => l.Province)
                .Include(l => l.Ward)
                .Include(l => l.Owner)
                .Include(l => l.Amenities)
                .Include(l => l.ListingImages)
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.ListingId == id && l.Status == "approved");

            if (Listing == null) return NotFound();

            ViewData["Title"] = Listing.Title;
            ViewData["Description"] = (Listing.Description ?? Listing.Title).Length > 150
                ? (Listing.Description ?? Listing.Title).Substring(0, 150) + "..."
                : (Listing.Description ?? Listing.Title);

            // Sort images (cover first)
            Listing.ListingImages = Listing.ListingImages
                .OrderByDescending(i => i.IsCover)
                .ThenBy(i => i.SortOrder)
                .ThenBy(i => i.ImageId)
                .ToList();

            var now = DateTime.UtcNow;
            var activeVip = await _context.UserVips.AsNoTracking()
                .Where(v => v.UserId == Listing.OwnerId && v.IsActive && v.ExpiresAt > now)
                .OrderByDescending(v => v.ExpiresAt)
                .FirstOrDefaultAsync();

            if (activeVip != null)
            {
                OwnerVipExpiresAt = activeVip.ExpiresAt;
                OwnerVipPackageName = string.IsNullOrWhiteSpace(activeVip.PackageName) ? null : activeVip.PackageName;
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var idClaim = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (long.TryParse(idClaim, out var uid))
                {
                    CurrentUserId = uid;
                    IsFavorited = await _context.UserFavorites.AsNoTracking()
                        .AnyAsync(f => f.UserId == uid && f.ListingId == id);
                }
            }

            LatestListingsSidebar = await _context.Listings
                .AsNoTracking()
                .Where(l => l.Status == "approved")
                .OrderByDescending(l => l.CreatedAt)
                .Select(l => new LatestItemVM
                {
                    ListingId = l.ListingId,
                    Title = l.Title,
                    Price = l.Price,
                    CreatedAt = l.CreatedAt,
                    CoverImage = l.ListingImages
                        .OrderByDescending(i => i.IsCover)
                        .ThenBy(i => i.SortOrder)
                        .Select(i => i.Url)
                        .FirstOrDefault()
                })
                .Take(7)
                .ToListAsync();

            return Page();
        }

        public string Relative(DateTime utc)
        {
            var diff = DateTime.UtcNow - utc;
            if (diff.TotalMinutes < 1) return "Vừa xong";
            if (diff.TotalHours < 1) return $"{(int)diff.TotalMinutes} phút trước";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours} giờ trước";
            if (diff.TotalDays < 7) return $"{(int)diff.TotalDays} ngày trước";
            return utc.ToLocalTime().ToString("dd/MM/yyyy");
        }
        public string Remain(DateTime? expiresUtc)
        {
            if (expiresUtc == null) return "";
            var diff = expiresUtc.Value - DateTime.UtcNow;
            if (diff.TotalSeconds <= 0) return "Hết hạn";
            if (diff.TotalDays >= 1) return $"{(int)Math.Ceiling(diff.TotalDays)} ngày còn lại";
            return diff.TotalHours >= 1
                ? $"{(int)Math.Ceiling(diff.TotalHours)} giờ còn lại"
                : $"{(int)Math.Ceiling(diff.TotalMinutes)} phút còn lại";
        }

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostToggleFavoriteAsync(long id)
        {
            if (User.Identity?.IsAuthenticated != true)
                return new JsonResult(new { success = false, requiresLogin = true });

            var idClaim = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!long.TryParse(idClaim, out var userId))
                return new JsonResult(new { success = false, message = "Invalid user" });

            var listingOwnerId = await _context.Listings
                .Where(l => l.ListingId == id)
                .Select(l => l.OwnerId)
                .FirstOrDefaultAsync();

            if (listingOwnerId == 0)
                return new JsonResult(new { success = false, message = "Listing không tồn tại" });

            if (listingOwnerId == userId)
                return new JsonResult(new { success = false, message = "Không thể lưu tin của chính bạn" });

            var fav = await _context.UserFavorites.FindAsync(userId, id);
            bool nowFavorited;
            if (fav == null)
            {
                _context.UserFavorites.Add(new UserFavorite
                {
                    UserId = userId,
                    ListingId = id,
                    CreatedAt = DateTime.UtcNow
                });
                nowFavorited = true;
            }
            else
            {
                _context.UserFavorites.Remove(fav);
                nowFavorited = false;
            }
            await _context.SaveChangesAsync();
            return new JsonResult(new { success = true, favorited = nowFavorited });
        }

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostReportAsync(long id, [FromForm] string reason)
        {
            var listingExists = await _context.Listings
                .AsNoTracking()
                .AnyAsync(l => l.ListingId == id);

            if (!listingExists)
                return new JsonResult(new { success = false, message = "Tin đăng không tồn tại." });

            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 10)
                return new JsonResult(new { success = false, message = "Lý do tối thiểu 10 ký tự." });

            long? reporterId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var idClaim = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (long.TryParse(idClaim, out var uid)) reporterId = uid;
            }

            var report = new ListingReport
            {
                ListingId = id,
                ReporterId = reporterId,
                Reason = reason.Trim(),
                Status = "open",
                CreatedAt = DateTime.UtcNow
            };

            _context.ListingReports.Add(report);
            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true });
        }
    }
}