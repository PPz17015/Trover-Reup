using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BusinessObjects.Models;
using TimTroProMaxApplication.Models;
using System.ComponentModel.DataAnnotations;

namespace TimTroProMaxApplication.Pages.Categories
{
    public class HomestayModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        private readonly ILogger<HomestayModel> _logger;

        public HomestayModel(TimTroProMaxContext context, ILogger<HomestayModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public int TotalListings { get; set; }
        public List<ListingViewModel> FeaturedListings { get; set; } = new();
        public List<ListingViewModel> RecentListings { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Price { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Area { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Filter { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                // Get all homestay listings with VIP information
                var query = _context.Listings
                    .Include(l => l.ListingImages)
                    .Include(l => l.Province)
                    .Include(l => l.Ward)
                    .Include(l => l.Owner)
                        .ThenInclude(o => o.UserVips.Where(uv => uv.IsActive && uv.ExpiresAt > DateTime.UtcNow))
                    .Where(l => l.ListingTypeId == 6) // Homestay type
                    .AsNoTracking();

                // Apply price filter
                if (!string.IsNullOrWhiteSpace(Price))
                {
                    var priceParts = Price.Split('-');
                    if (priceParts.Length == 2)
                    {
                        if (decimal.TryParse(priceParts[0], out var minPrice) && decimal.TryParse(priceParts[1], out var maxPrice))
                        {
                            query = query.Where(l => l.Price >= minPrice * 1000000 && l.Price <= maxPrice * 1000000);
                        }
                    }
                    else if (decimal.TryParse(Price, out var exactPrice))
                    {
                        query = query.Where(l => l.Price >= exactPrice * 1000000 && l.Price < (exactPrice + 1) * 1000000);
                    }
                }

                // Apply area filter
                if (!string.IsNullOrWhiteSpace(Area))
                {
                    var areaParts = Area.Split('-');
                    if (areaParts.Length == 2)
                    {
                        if (decimal.TryParse(areaParts[0], out var minArea) && decimal.TryParse(areaParts[1], out var maxArea))
                        {
                            query = query.Where(l => l.AreaM2 >= minArea && l.AreaM2 <= maxArea);
                        }
                    }
                    else if (decimal.TryParse(Area, out var exactArea))
                    {
                        query = query.Where(l => l.AreaM2 >= exactArea && l.AreaM2 < exactArea + 10);
                    }
                }

                // Apply other filters
                if (Filter == "vip")
                {
                    query = query.Where(l => l.IsVip);
                }
                else if (Filter == "hot")
                {
                    query = query.Where(l => l.IsHot);
                }

                TotalListings = await query.CountAsync();

                // Get featured listings (VIP + recent)
                var listings = await query
                    .OrderByDescending(l => l.IsVip)
                    .ThenByDescending(l => l.IsHot)
                    .ThenByDescending(l => l.CreatedAt)
                    .Take(20)
                    .ToListAsync();

                // Process listings to determine VIP level and sort by VIP level then by date
                FeaturedListings = listings.Select(l => new ListingViewModel
                {
                    ListingId = (int)l.ListingId,
                    Title = l.Title,
                    Description = l.Description,
                    Price = l.Price,
                    AreaM2 = l.AreaM2,
                    VipRank = GetVipLevel(l),
                    CoverImage = l.ListingImages
                        .Where(li => li.IsCover)
                        .Select(li => li.Url)
                        .FirstOrDefault(),
                    ImageCount = l.ListingImages.Count,
                    ProvinceName = l.Province != null ? l.Province.Name : "",
                    WardName = l.Ward != null ? l.Ward.Name : "",
                    OwnerName = l.Owner != null ? l.Owner.FullName : "Ẩn danh",
                    OwnerPhone = l.Owner != null ? l.Owner.Phone : "",
                    CreatedAt = l.CreatedAt,
                    ListingTypeId = l.ListingTypeId
                })
                .OrderByDescending(l => l.VipRank) // VIP cao nhất trước
                .ThenByDescending(l => l.CreatedAt) // Cùng VIP thì theo ngày đăng
                .ToList();

                // Get recent listings
                var recentListings = await query
                    .OrderByDescending(l => l.CreatedAt)
                    .Take(5)
                    .ToListAsync();

                RecentListings = recentListings.Select(l => new ListingViewModel
                {
                    ListingId = (int)l.ListingId,
                    Title = l.Title,
                    Price = l.Price,
                    CoverImage = l.ListingImages
                        .Where(li => li.IsCover)
                        .Select(li => li.Url)
                        .FirstOrDefault(),
                    CreatedAt = l.CreatedAt,
                    ListingTypeId = l.ListingTypeId
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading homestay listings");
                FeaturedListings = new List<ListingViewModel>();
                RecentListings = new List<ListingViewModel>();
            }
        }

        public string GetVipClass(int vipRank)
        {
            return vipRank switch
            {
                4 => "vip-special",
                3 => "vip-1",
                2 => "vip-2",
                1 => "vip-3",
                _ => ""
            };
        }

        public string GetVipBadge(int vipRank)
        {
            return vipRank switch
            {
                4 => "VIP SPECIAL",
                3 => "VIP 1",
                2 => "VIP 2",
                1 => "VIP 3",
                _ => ""
            };
        }

        public string GetTimeAgo(DateTime createdAt)
        {
            var timeSpan = DateTime.UtcNow - createdAt;
            
            if (timeSpan.TotalMinutes < 1)
                return "Vừa xong";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes} phút trước";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours} giờ trước";
            if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays} ngày trước";
            
            return createdAt.ToString("dd/MM/yyyy");
        }

        private int GetVipLevel(Listing listing)
        {
            // Check if owner has active VIP package
            var ownerVip = listing.Owner?.UserVips?.FirstOrDefault(uv => uv.IsActive && uv.ExpiresAt > DateTime.UtcNow);
            if (ownerVip != null)
            {
                // Determine VIP level based on package type (theo hệ thống thực tế)
                return ownerVip.PackageId switch
                {
                    // VIP Special (Tin VIP Nổi Bật) - PackageId 1,2,3
                    1 or 2 or 3 => 4, // VIP Special - Màu đỏ, in hoa
                    // VIP 1 (Tin VIP 1) - PackageId 4,5,6  
                    4 or 5 or 6 => 3, // VIP 1 - Màu hồng, in hoa
                    // VIP 2 (Tin VIP 2) - PackageId 7,8,9
                    7 or 8 or 9 => 2, // VIP 2 - Màu cam, in hoa
                    // VIP 3 (Tin VIP 3) - PackageId 10,11,12
                    10 or 11 or 12 => 1, // VIP 3 - Màu xanh, in hoa
                    _ => 0  // No VIP
                };
            }
            
            // Check if listing has VIP status and is not expired (fallback)
            if (listing.IsVip && listing.VipExpiresAt.HasValue && listing.VipExpiresAt > DateTime.UtcNow)
            {
                // Determine VIP level based on priority
                return listing.Priority switch
                {
                    4 => 4, // VIP Special
                    3 => 3, // VIP 1
                    2 => 2, // VIP 2
                    1 => 1, // VIP 3
                    _ => 0  // No VIP
                };
            }
            
            return 0; // No VIP
        }
    }
}
