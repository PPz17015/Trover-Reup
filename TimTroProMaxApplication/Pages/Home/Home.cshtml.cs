using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static TimTroProMaxApplication.Pages.Home.HomeModel.FeaturedListingVM;
using TimTroProMaxApplication.Helpers;
using TimTroProMaxApplication.Services;

namespace TimTroProMaxApplication.Pages.Home
{
    public partial class HomeModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        private readonly IOnlineUserTracker _tracker;
        public HomeModel(TimTroProMaxContext context, IOnlineUserTracker tracker) // ctor updated
        {
            _context = context;
            _tracker = tracker;
        }

        [BindProperty(SupportsGet = true)]
        public string? Q { get; set; }
        [BindProperty(SupportsGet = true)]
        public int? ProvinceId { get; set; }
        [BindProperty(SupportsGet = true)]
        public int? WardId { get; set; }
        [BindProperty(SupportsGet = true)]
        public bool? FurnishedFilter { get; set; }
        [BindProperty(SupportsGet = true)]
        public bool? InternetFilter { get; set; }
        [BindProperty(SupportsGet = true)]
        public bool? PetFilter { get; set; }
        [BindProperty(SupportsGet = true)]
        public byte? ListingTypeId { get; set; }
        [BindProperty(SupportsGet = true)]
        public List<int>? AmenityIds { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? PriceMinVnd { get; set; }
        [BindProperty(SupportsGet = true)]
        public decimal? PriceMaxVnd { get; set; }
        [BindProperty(SupportsGet = true)]
        public decimal? AreaMinM2 { get; set; }
        [BindProperty(SupportsGet = true)]
        public decimal? AreaMaxM2 { get; set; }

        // phan^ trnag
        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;
        public int PageSize => 7;
        public int TotalCount { get; private set; }
        public int TotalPages { get; private set; }

        public sealed class FeedbackCardVM
        {
            public string DisplayName { get; set; } = "Ẩn danh";
            public string? Message { get; set; }
            public DateTime CreatedAt { get; set; }
        }
        public List<FeedbackCardVM> TopFiveStarFeedbacks { get; private set; } = new();

        public List<Province> Provinces { get; private set; } = new();
        public List<Ward> Wards { get; private set; } = new();
        public List<ListingType> ListingTypes { get; private set; } = new();
        public List<Amenity> Amenities { get; private set; } = new();
        public long? CurrentUserId { get; private set; }
        public HashSet<long> FavoriteListingIds { get; private set; } = new();
        public List<FeaturedListingVM> FeaturedListings { get; private set; } = new();
        public List<LatestItemVM> LatestListingsSidebar { get; private set; } = new();


        // pakage id
        private static readonly HashSet<int> FeaturedPackageIds = new([1, 2, 3]);
        private static readonly HashSet<int> Vip1PackageIds = new([4, 5, 6]);
        private static readonly HashSet<int> Vip2PackageIds = new([7, 8, 9]);
        private static readonly HashSet<int> Vip3PackageIds = new([10, 11, 12]);

        public class FeaturedListingVM
        {
            public long ListingId { get; set; }
            public long OwnerId { get; set; }
            public string Title { get; set; } = string.Empty;
            public string? Description { get; set; }
            public decimal Price { get; set; }
            public decimal AreaM2 { get; set; }
            public DateTime CreatedAt { get; set; }
            public string? ProvinceName { get; set; }
            public string? WardName { get; set; }
            public string? StreetAddress { get; set; }
            public string? GenderPref { get; set; }
            public string OwnerFullName { get; set; } = string.Empty;
            public string? OwnerPhone { get; set; }
            public string ListingTypeName { get; set; } = string.Empty;
            public byte ListingTypeId { get; set; }
            public string? CoverImage { get; set; }
            public List<string> ImageUrls { get; set; } = new();
            public bool InternetIncluded { get; set; }
            public bool Furnished { get; set; }
            public bool PetAllowed { get; set; }
            public int VipRank { get; set; }
            public string? PackageCode { get; set; }
            public string? PackageName { get; set; }
            public DateTime? VipExpiresAt { get; set; }
            public bool IsFavorited { get; set; }
            public string DisplayPriceMillions => (Price / 1_000_000m).ToString("0.##", CultureInfo.InvariantCulture);
            public string DisplayPriceWithUnit => PriceDisplayHelper.FormatPriceWithUnit(Price, this.ListingTypeId);
            public string FullAddress => string.Join(", ", new[] { StreetAddress, WardName, ProvinceName }.Where(s => !string.IsNullOrWhiteSpace(s)));
            public string GenderDisplay => string.IsNullOrWhiteSpace(GenderPref) ? "Không giới hạn" :
                (GenderPref == "M" ? "Nam" : (GenderPref == "F" ? "Nữ" : "Khác"));
            public string ShortDescription
            {
                get
                {
                    if (string.IsNullOrWhiteSpace(Description)) return "";
                    var t = Description.Trim();
                    return t.Length <= 200 ? t : t[..200] + "...";
                }
            }
            public class LatestItemVM
            {
                public long ListingId { get; set; }
                public string Title { get; set; } = string.Empty;
                public decimal Price { get; set; }
                public DateTime CreatedAt { get; set; }
                public string? CoverImage { get; set; }
                public byte ListingTypeId { get; set; }
                public string DisplayPriceMillions => (Price / 1_000_000m).ToString("0.##", CultureInfo.InvariantCulture);
                public string DisplayPriceWithUnit => PriceDisplayHelper.FormatPriceWithUnit(Price, ListingTypeId);
            }
        }
        // Quick stats
        public long TotalApprovedListings { get; private set; } // added
        public long TotalUsers { get; private set; }            // added
        public int OnlineNow { get; private set; }              // added

        public string TotalListingsDisplay => FormatCompact(TotalApprovedListings);
        public string TotalUsersDisplay => FormatCompact(TotalUsers);
        public string OnlineNowDisplay => OnlineNow.ToString("N0", CultureInfo.InvariantCulture);

        public async Task OnGetAsync()
        {
            TotalApprovedListings = await _context.Listings.AsNoTracking().LongCountAsync(l => l.Status == "approved");
            TotalUsers = await _context.Users.AsNoTracking().LongCountAsync();
            OnlineNow = _tracker.GetOnlineCount(TimeSpan.FromMinutes(5));
            if (User.Identity?.IsAuthenticated == true)
            {
                var idClaim = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (long.TryParse(idClaim, out var uid))
                {
                    CurrentUserId = uid;
                    FavoriteListingIds = (await _context.UserFavorites
                        .Where(f => f.UserId == uid)
                        .Select(f => f.ListingId)
                        .ToListAsync()).ToHashSet();
                }
            }
            var now = DateTime.UtcNow;

            // Load data
            Provinces = await _context.Provinces.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
            if (ProvinceId.HasValue)
            {
                Wards = await _context.Wards.AsNoTracking()
                    .Where(w => w.ProvinceId == ProvinceId.Value)
                    .OrderBy(w => w.Name)
                    .ToListAsync();
            }
            ListingTypes = await _context.ListingTypes.AsNoTracking().OrderBy(t => t.Name).ToListAsync();
            Amenities = await _context.Amenities.AsNoTracking().OrderBy(a => a.Name).ToListAsync();

            var pkgDict = await _context.Packages
                .AsNoTracking()
                .Select(p => new { p.PackageId, p.Code, p.Name })
                .ToDictionaryAsync(p => p.PackageId, p => p);

            IQueryable<Listing> query = _context.Listings
                .AsNoTracking()
                .Include(l => l.Owner)
                .Include(l => l.ListingType)
                .Include(l => l.Province)
                .Include(l => l.Ward)
                .Include(l => l.ListingImages)
                .Include(l => l.Amenities)
                .Where(l => l.Status == "approved");

            if (!string.IsNullOrWhiteSpace(Q))
            {
                var kw = Q.Trim();
                query = query.Where(l => l.Title.Contains(kw));
            }
            if (ProvinceId.HasValue)
                query = query.Where(l => l.ProvinceId == ProvinceId.Value);
            if (WardId.HasValue)
                query = query.Where(l => l.WardId == WardId.Value);
            if (ListingTypeId.HasValue)
                query = query.Where(l => l.ListingTypeId == ListingTypeId.Value);
            if (FurnishedFilter.HasValue)
                query = query.Where(l => l.Furnished == FurnishedFilter.Value);
            if (InternetFilter.HasValue)
                query = query.Where(l => l.InternetIncluded == InternetFilter.Value);
            if (PetFilter.HasValue)
                query = query.Where(l => l.PetAllowed == PetFilter.Value);
            if (PriceMinVnd.HasValue)
                query = query.Where(l => l.Price >= PriceMinVnd.Value);
            if (PriceMaxVnd.HasValue)
                query = query.Where(l => l.Price <= PriceMaxVnd.Value);
            if (AreaMinM2.HasValue)
                query = query.Where(l => l.AreaM2 >= AreaMinM2.Value);
            if (AreaMaxM2.HasValue)
                query = query.Where(l => l.AreaM2 <= AreaMaxM2.Value);
            if (AmenityIds != null && AmenityIds.Count > 0)
            {
                foreach (var aid in AmenityIds)
                {
                    int idCopy = aid;
                    query = query.Where(l => l.Amenities.Any(a => a.AmenityId == idCopy));
                }
            }

            // Fetch listings + current VIP of the owner
            var raw = await query
                .Select(l => new
                {
                    Listing = l,
                    ActiveVip = _context.UserVips
                        .Where(v => v.UserId == l.OwnerId && v.IsActive && v.ExpiresAt > now)
                        .OrderByDescending(v => v.ExpiresAt)
                        .Select(v => new { v.PackageId, v.PackageName, v.ExpiresAt })
                        .FirstOrDefault()
                })
                .ToListAsync();

            // Order by VIP priority, then expiry, then created; compute VM
            var ordered = raw
                .Select(x =>
                {
                    int? activePackageId = x.ActiveVip?.PackageId;
                    string? code = null;
                    string? name = null;
                    DateTime? expires = null;
                    if (activePackageId.HasValue && pkgDict.TryGetValue(activePackageId.Value, out var pkg))
                    {
                        code = pkg.Code;
                        name = x.ActiveVip!.PackageName ?? pkg.Name;
                        expires = x.ActiveVip!.ExpiresAt;
                    }
                    int rank = GetVipPriorityByPackageId(activePackageId);
                    var imgs = x.Listing.ListingImages
                        .OrderByDescending(i => i.IsCover)
                        .ThenBy(i => i.SortOrder)
                        .ThenBy(i => i.ImageId)
                        .Select(i => i.Url)
                        .Where(u => !string.IsNullOrWhiteSpace(u))
                        .Take(4)
                        .ToList();

                    var cover = imgs.FirstOrDefault();

                    return new
                    {
                        VM = new FeaturedListingVM
                        {
                            ListingId = x.Listing.ListingId,
                            OwnerId = x.Listing.OwnerId,
                            Title = x.Listing.Title,
                            Description = x.Listing.Description,
                            Price = x.Listing.Price,
                            AreaM2 = x.Listing.AreaM2,
                            CreatedAt = x.Listing.CreatedAt,
                            ListingTypeName = x.Listing.ListingType.Name,
                            ListingTypeId = x.Listing.ListingTypeId,
                            ProvinceName = x.Listing.Province != null ? x.Listing.Province.Name : null,
                            WardName = x.Listing.Ward != null ? x.Listing.Ward.Name : null,
                            StreetAddress = x.Listing.StreetAddress,
                            GenderPref = x.Listing.GenderPref,
                            InternetIncluded = x.Listing.InternetIncluded,
                            Furnished = x.Listing.Furnished,
                            PetAllowed = x.Listing.PetAllowed,
                            OwnerFullName = x.Listing.Owner.FullName,
                            OwnerPhone = x.Listing.Owner.Phone,
                            CoverImage = cover,
                            VipRank = rank,
                            PackageCode = code,
                            PackageName = name,
                            VipExpiresAt = expires,
                            ImageUrls = imgs
                        },
                        Rank = rank,
                        Expires = expires
                    };
                })
                .OrderBy(r => r.Rank)
                .ThenByDescending(r => r.Expires ?? DateTime.MinValue)
                .ThenByDescending(r => r.VM.CreatedAt)
                .ToList();

            // phan trang
            TotalCount = ordered.Count;
            TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
            if (PageIndex < 1) PageIndex = 1;
            if (TotalPages > 0 && PageIndex > TotalPages) PageIndex = TotalPages;

            FeaturedListings = ordered
                .Skip((PageIndex - 1) * PageSize)
                .Take(PageSize)
                .Select(r => r.VM)
                .ToList();

            if (CurrentUserId.HasValue && FavoriteListingIds.Count > 0)
            {
                foreach (var item in FeaturedListings)
                {
                    item.IsFavorited = FavoriteListingIds.Contains(item.ListingId);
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
                    ListingTypeId = l.ListingTypeId,
                    CoverImage = l.ListingImages
                        .OrderByDescending(i => i.IsCover)
                        .ThenBy(i => i.SortOrder)
                        .Select(i => i.Url)
                        .FirstOrDefault()
                })
                .Take(10)
                .ToListAsync();

            TopFiveStarFeedbacks = await _context.Feedbacks
                .AsNoTracking()
                .Where(f => f.Rating == 5)
                .Include(f => f.User)
                .OrderByDescending(f => f.CreatedAt)
                .Take(3)
                .Select(f => new FeedbackCardVM
                {
                    DisplayName = string.IsNullOrEmpty(f.User!.FullName) ? "Ẩn danh" : f.User.FullName,
                    Message = f.Message,
                    CreatedAt = f.CreatedAt
                })
                .ToListAsync();
        }

        private static string FormatCompact(long n)
        {
            if (n >= 1_000_000_000) return (n / 1_000_000_000d).ToString("0.#", CultureInfo.InvariantCulture) + "B+";
            if (n >= 1_000_000) return (n / 1_000_000d).ToString("0.#", CultureInfo.InvariantCulture) + "M+";
            if (n >= 1_000) return (n / 1_000d).ToString("0.#", CultureInfo.InvariantCulture) + "K+";
            return n.ToString("N0", CultureInfo.InvariantCulture);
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

        private static int GetVipPriorityByPackageId(int? packageId)
        {
            if (!packageId.HasValue) return 5;
            int id = packageId.Value;
            if (FeaturedPackageIds.Contains(id)) return 0;
            if (Vip1PackageIds.Contains(id)) return 1;
            if (Vip2PackageIds.Contains(id)) return 2;
            if (Vip3PackageIds.Contains(id)) return 3;
            return 4;
        }

        public string GetRelativeTime(DateTime utc)
        {
            var diff = DateTime.UtcNow - utc;
            if (diff.TotalMinutes < 1) return "Vừa xong";
            if (diff.TotalHours < 1) return $"{(int)diff.TotalMinutes} phút trước";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours} giờ trước";
            if (diff.TotalDays < 7) return $"{(int)diff.TotalDays} ngày trước";
            return utc.ToLocalTime().ToString("dd/MM/yyyy");
        }
    }
}