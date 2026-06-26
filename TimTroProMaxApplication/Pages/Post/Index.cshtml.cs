using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using TimTroProMaxApplication.Services;

namespace TimTroProMaxApplication.Pages.Post
{
    [Authorize] // Require authenticated user to access the page
    public class IndexModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IMemoryCache _cache;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(TimTroProMaxContext context, IWebHostEnvironment env, IMemoryCache cache, ICloudinaryService cloudinaryService, ILogger<IndexModel> logger)
        {
            _context = context;
            _env = env;
            _cache = cache;
            _cloudinaryService = cloudinaryService;
            _logger = logger;
        }

        public IList<ListingType> ListingTypes { get; private set; } = new List<ListingType>();
        public IList<Province> Provinces { get; private set; } = new List<Province>();
        public IList<Amenity> Amenities { get; private set; } = new List<Amenity>();

        [BindProperty]
        public InputModel Input { get; set; } = new();

        // Whether the current user has an active VIP package
        public bool HasVip { get; private set; }
        // Latest UserVip (active or scheduled) for display
        public UserVip? ActiveVip { get; private set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        public class InputModel
        {
            public byte ListingTypeId { get; set; }
            public int ProvinceId { get; set; }
            public int? WardId { get; set; }
            public string StreetAddress { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public decimal Area { get; set; }
            public byte? MaxOccupants { get; set; }
            public string? GenderPref { get; set; }
            public decimal? ElectricityPrice { get; set; }
            public decimal? WaterPrice { get; set; }
            public bool InternetIncluded { get; set; }
            public bool PetAllowed { get; set; }
            public bool Furnished { get; set; }
            public List<short> AmenityIds { get; set; } = new();
            public string CloudinaryUrls { get; set; } = string.Empty;
        }

        public async Task OnGetAsync()
        {
            await LoadLookupsAsync();

            // Chặn đăng nếu user chưa có VIP còn hiệu lực
            if (TryGetUserId(out var uid))
            {
                var now = DateTime.UtcNow;
                ActiveVip = await _context.UserVips
                    .Where(v => v.UserId == uid && v.ExpiresAt > now && v.IsActive)
                    .OrderByDescending(v => v.ExpiresAt)
                    .FirstOrDefaultAsync();
                HasVip = ActiveVip != null;
                if (!HasVip)
                {
                    TempData["SuccessMessage"] = null;
                    ModelState.AddModelError(string.Empty, "Bạn cần mua gói VIP để đăng bài. Vui lòng vào trang Thanh toán.");
                }
            }
        }

        private async Task LoadLookupsAsync()
        {
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            };

            if (!_cache.TryGetValue("lookups:listingTypes", out IList<ListingType>? cachedTypes))
            {
                cachedTypes = await _context.ListingTypes.AsNoTracking().OrderBy(t => t.Name).ToListAsync();
                _cache.Set("lookups:listingTypes", cachedTypes, cacheOptions);
            }
            ListingTypes = cachedTypes ?? new List<ListingType>();

            if (!_cache.TryGetValue("lookups:provinces", out IList<Province>? cachedProvinces))
            {
                cachedProvinces = await _context.Provinces.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
                _cache.Set("lookups:provinces", cachedProvinces, cacheOptions);
            }
            Provinces = cachedProvinces ?? new List<Province>();

            if (!_cache.TryGetValue("lookups:amenities", out IList<Amenity>? cachedAmenities))
            {
                cachedAmenities = await _context.Amenities.AsNoTracking().OrderBy(a => a.Name).ToListAsync();
                _cache.Set("lookups:amenities", cachedAmenities, cacheOptions);
            }
            Amenities = cachedAmenities ?? new List<Amenity>();
        }

        // AJAX
        public async Task<JsonResult> OnGetWardsAsync(int provinceId)
        {
            var wards = await _context.Wards
                .AsNoTracking()
                .Where(w => w.ProvinceId == provinceId)
                .OrderBy(w => w.Name)
                .Select(w => new { w.WardId, w.Name })
                .ToListAsync();

            return new JsonResult(wards);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadLookupsAsync();

            if (!TryGetUserId(out var ownerId))
            {
                ModelState.AddModelError(string.Empty, "Bạn cần đăng nhập để đăng tin.");
                return Page();
            }

            // Validate Cloudinary URLs
            if (string.IsNullOrEmpty(Input.CloudinaryUrls))
                ModelState.AddModelError(string.Empty, "Vui lòng chọn ít nhất một ảnh.");
            else
            {
                // Validate Cloudinary URLs format and count
                var urls = Input.CloudinaryUrls.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (urls.Length == 0)
                {
                    ModelState.AddModelError(string.Empty, "Vui lòng chọn ít nhất một ảnh.");
                }
                else if (urls.Length > 12)
                {
                    ModelState.AddModelError(string.Empty, "Tối đa 12 ảnh được phép.");
                }
                else
                {
                    // Validate each URL format
                    foreach (var url in urls)
                    {
                        if (!IsValidCloudinaryUrl(url.Trim()))
                        {
                            ModelState.AddModelError(string.Empty, "Một hoặc nhiều ảnh không hợp lệ. Vui lòng upload lại.");
                            break;
                        }
                    }
                }
            }
            
            if (!ListingTypes.Any(t => t.ListingTypeId == Input.ListingTypeId))
                ModelState.AddModelError(nameof(Input.ListingTypeId), "Loại hình không hợp lệ.");
            if (Input.ProvinceId <= 0)
                ModelState.AddModelError(nameof(Input.ProvinceId), "Vui lòng chọn tỉnh/thành phố.");
            if (Input.WardId is null || Input.WardId <= 0)
                ModelState.AddModelError(nameof(Input.WardId), "Vui lòng chọn phường/xã.");

            if (!ModelState.IsValid)
                return Page();

            // Validate ward belongs to selected province
            var ward = await _context.Wards.AsNoTracking().FirstOrDefaultAsync(w => w.WardId == Input.WardId);
            if (ward == null || ward.ProvinceId != Input.ProvinceId)
            {
                ModelState.AddModelError(nameof(Input.WardId), "Phường/xã không hợp lệ cho tỉnh/thành đã chọn.");
                return Page();
            }

            // Kiểm tra VIP khi submit
            var nowCheck = DateTime.UtcNow;
            bool hasVipCheck = await _context.UserVips.AnyAsync(v => v.UserId == ownerId && v.ExpiresAt > nowCheck && v.IsActive);
            if (!hasVipCheck)
            {
                ModelState.AddModelError(string.Empty, "Bạn chưa có VIP còn hiệu lực. Hãy mua gói trước khi đăng bài.");
                return Page();
            }

            // Store price in 'triệu VND' unit to avoid overflow; adjust display elsewhere as needed
            decimal storedPrice = Input.Price;

            var listing = new BusinessObjects.Models.Listing
            {
                OwnerId = ownerId,
                ListingTypeId = Input.ListingTypeId,
                Title = Input.Title.Trim(),
                Description = Input.Description.Trim(),
                Price = storedPrice,
                AreaM2 = Input.Area,
                ProvinceId = Input.ProvinceId,
                WardId = Input.WardId,
                StreetAddress = Input.StreetAddress.Trim(),
                MaxOccupants = Input.MaxOccupants,
                GenderPref = string.IsNullOrWhiteSpace(Input.GenderPref) ? null : Input.GenderPref,
                ElectricityPrice = Input.ElectricityPrice,
                WaterPrice = Input.WaterPrice,
                InternetIncluded = Input.InternetIncluded,
                PetAllowed = Input.PetAllowed,
                Furnished = Input.Furnished,
                Status = "approved", //đặt tạm mặc định là ạp ru, sửa sau
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsVip = false,
                IsHot = false,
                Priority = 0
            };

            if (Input.AmenityIds?.Count > 0)
            {
                var amenities = await _context.Amenities
                    .Where(a => Input.AmenityIds.Contains(a.AmenityId))
                    .ToListAsync();
                foreach (var a in amenities)
                    listing.Amenities.Add(a);
            }

            // Use transaction to ensure atomicity
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Listings.AddAsync(listing);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(Input.CloudinaryUrls))
                {
                    // Parse Cloudinary URLs and save to database
                    var urls = Input.CloudinaryUrls.Split(',', StringSplitOptions.RemoveEmptyEntries);
                    
                    int sort = 0;
                    foreach (var url in urls)
                    {
                        _context.ListingImages.Add(new ListingImage
                        {
                            ListingId = listing.ListingId,
                            Url = url.Trim(),
                            SortOrder = sort,
                            IsCover = sort == 0,
                            CreatedAt = DateTime.UtcNow
                        });
                        sort++;
                    }

                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                
                // Cleanup Cloudinary images if they were uploaded
                if (!string.IsNullOrEmpty(Input.CloudinaryUrls))
                {
                    await CleanupCloudinaryImagesAsync(Input.CloudinaryUrls);
                }
                
                _logger.LogError(ex, "Error creating listing for user {UserId}", ownerId);
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi đăng tin. Vui lòng thử lại.");
                return Page();
            }

            SuccessMessage = "Đăng tin thành công!";
            return RedirectToPage();
        }

        private async Task CleanupCloudinaryImagesAsync(string cloudinaryUrls)
        {
            try
            {
                var urls = cloudinaryUrls.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var url in urls)
                {
                    try
                    {
                        var publicId = ExtractPublicIdFromUrl(url.Trim());
                        if (!string.IsNullOrEmpty(publicId))
                        {
                            await _cloudinaryService.DeleteImageAsync(publicId);
                            _logger.LogInformation("Successfully cleaned up Cloudinary image: {PublicId}", publicId);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to cleanup Cloudinary image: {Url}", url);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during Cloudinary cleanup process");
            }
        }

        private bool IsValidCloudinaryUrl(string url)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(url))
                    return false;
                
                // Check if it's a valid URI
                if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                    return false;
                
                // Check if it's a Cloudinary URL
                if (!uri.Host.Contains("cloudinary.com", StringComparison.OrdinalIgnoreCase))
                    return false;
                
                // Check if it contains the expected path structure
                var path = uri.AbsolutePath.ToLowerInvariant();
                if (!path.Contains("/image/upload/"))
                    return false;
                
                // Check if URL is not too long (database constraint)
                if (url.Length > 500)
                    return false;
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating Cloudinary URL: {Url}", url);
                return false;
            }
        }

        private string ExtractPublicIdFromUrl(string cloudinaryUrl)
        {
            try
            {
                // Extract public ID from Cloudinary URL
                // Format: https://res.cloudinary.com/{cloud_name}/image/upload/v{version}/{public_id}.{format}
                var uri = new Uri(cloudinaryUrl);
                var pathSegments = uri.Segments;
                
                // Find the segment after "upload/"
                for (int i = 0; i < pathSegments.Length - 1; i++)
                {
                    if (pathSegments[i].Equals("upload/", StringComparison.OrdinalIgnoreCase))
                    {
                        // Get the next segment which should be the public ID
                        var publicIdWithVersion = pathSegments[i + 1];
                        // Remove version prefix if present (v1234567890/)
                        if (publicIdWithVersion.StartsWith("v") && publicIdWithVersion.Contains("/"))
                        {
                            return publicIdWithVersion.Substring(publicIdWithVersion.IndexOf("/") + 1);
                        }
                        return publicIdWithVersion.TrimEnd('/');
                    }
                }
                
                // Fallback: try to extract from the last segment
                var lastSegment = pathSegments[pathSegments.Length - 1];
                return lastSegment.Split('.')[0]; // Remove file extension
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to extract public ID from URL: {Url}", cloudinaryUrl);
                return string.Empty;
            }
        }

        private bool TryGetUserId(out long userId)
        {
            userId = 0;
            // Try common claim types used by JWT providers
            string[] claimTypes = new[]
            {
                ClaimTypes.NameIdentifier,
                "sub",
                "userId",
                "userid",
                "uid"
            };

            foreach (var type in claimTypes)
            {
                var claim = User.FindFirst(type);
                if (claim != null && long.TryParse(claim.Value, out userId))
                    return true;
            }
            return false;
        }
    }
}