using BusinessObjects.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using TimTroProMaxApplication.Models;

namespace TimTroProMaxApplication.Pages.Profile
{
    public class IndexModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(TimTroProMaxContext context, ILogger<IndexModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<PostedPost> PostedPosts { get; set; } = new();
        public List<TransactionHistory> TransactionHistory { get; set; } = new();
        public List<TimTroProMaxApplication.Models.Notification> Notifications { get; set; } = new();
        //phan` savepost 
        public List<SavedPostVM> SavedPosts { get; private set; } = new();

        public class SavedPostVM
        {
            public long ListingId { get; set; }
            public string Title { get; set; } = "";
            public decimal Price { get; set; }
            public decimal Area { get; set; }
            public string? Address { get; set; }
            public bool Furnished { get; set; }
            public bool InternetIncluded { get; set; }
            public bool PetAllowed { get; set; }
            public DateTime CreatedAt { get; set; }
            public string? CoverImage { get; set; }
            public string? ListingTypeName { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                if (TryGetUserId(out long userId))
                {
                    _logger.LogInformation("Profile page loaded for user ID: {UserId}", userId);
                    await LoadUserData(userId);

                    // Prefill editable fields from database
                    var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId);
                    if (user != null)
                    {
                        FullName = user.FullName ?? string.Empty;
                        Phone = user.Phone;
                    }
                }
                else
                {
                    _logger.LogWarning("Could not determine user ID for profile page");
                }

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading profile page");
                return Page();
            }
        }

        private async Task LoadUserData(long userId)
        {
            try
            {
                _logger.LogInformation("LoadUserData called with userId: {UserId}", userId);
                
                await LoadPostedPostsAsync(userId);
                await LoadTransactionHistoryAsync(userId);
                await LoadNotificationsAsync(userId);

                await LoadSavedPostsAsync(userId);
                _logger.LogInformation("Loaded {Count} saved posts for user {UserId}", SavedPosts.Count, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user data for userId: {UserId}", userId);
            }
        }

        private async Task LoadPostedPostsAsync(long userId)
        {
            try
            {
                _logger.LogInformation("Loading posts for user ID: {UserId}", userId);

                var listings = await _context.Listings
                    .Include(l => l.ListingImages)
                    .Include(l => l.ListingType)
                    .Include(l => l.Province)
                    .Include(l => l.Ward)
                    .Where(l => l.OwnerId == userId)
                    .OrderByDescending(l => l.CreatedAt)
                    .ToListAsync();

                _logger.LogInformation("Found {Count} listings for user {UserId}", listings.Count, userId);

                PostedPosts = listings.Select(l => new PostedPost
                {
                    Id = (int)l.ListingId,
                    Title = l.Title,
                    Price = l.Price,
                    Area = (int)l.AreaM2,
                    StreetAddress = l.StreetAddress,
                    MaxOccupants = (int)l.MaxOccupants,
                    Description = l.Description,
                    CreatedAt = l.CreatedAt,
                    UpdatedAt = l.UpdatedAt,
                    Images = l.ListingImages?.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList() ?? new List<string>(),
                    CoverImage = l.ListingImages?.OrderByDescending(i => i.IsCover).ThenBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "/images/no-image.jpg",
                    ListingType = l.ListingType?.Name ?? "N/A",
                    Province = l.Province?.Name ?? "N/A",
                    Ward = l.Ward?.Name ?? "N/A",
                    IsVip = l.IsVip,
                    IsHot = l.IsHot,
                    Status = l.Status,
                    Address = string.Join(", ", new[] { l.StreetAddress, l.Ward?.Name, l.Province?.Name }
                        .Where(s => !string.IsNullOrWhiteSpace(s)))
                }).ToList();

                _logger.LogInformation("Successfully loaded {Count} posts for user {UserId}", PostedPosts.Count, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading posted posts for user {UserId}", userId);
                PostedPosts = new List<PostedPost>();
            }
        }

        private async Task LoadSavedPostsAsync(long userId)
        {
            try
            {
                // 1. Get favorites (ListingId + khi lưu để giữ thứ tự)
                var favs = await _context.UserFavorites
                    .Where(f => f.UserId == userId)
                    .Select(f => new { f.ListingId, f.CreatedAt })
                    .ToListAsync();

                if (favs.Count == 0)
                {
                    SavedPosts = new();
                    return;
                }

                var favOrder = favs.ToDictionary(x => x.ListingId, x => x.CreatedAt);
                var listingIds = favs.Select(f => f.ListingId).ToList();

                // 2. Load listings with necessary includes
                var listings = await _context.Listings
                    .AsNoTracking()
                    .Where(l => listingIds.Contains(l.ListingId))
                    .Include(l => l.ListingImages)
                    .Include(l => l.ListingType)
                    .Include(l => l.Province)
                    .Include(l => l.Ward)
                    .ToListAsync();

                // 3. Project to VM
                var vms = listings.Select(l =>
                {
                    var cover = l.ListingImages
                        .OrderByDescending(i => i.IsCover)
                        .ThenBy(i => i.SortOrder)
                        .Select(i => i.Url)
                        .FirstOrDefault();

                    return new SavedPostVM
                    {
                        ListingId = l.ListingId,
                        Title = l.Title,
                        Price = l.Price,
                        Area = l.AreaM2,
                        Address = string.Join(", ", new[]
                        {
                            l.StreetAddress,
                            l.Ward?.Name,
                            l.Province?.Name
                        }.Where(s => !string.IsNullOrWhiteSpace(s))),
                        Furnished = l.Furnished,
                        InternetIncluded = l.InternetIncluded,
                        PetAllowed = l.PetAllowed,
                        CreatedAt = l.CreatedAt,
                        CoverImage = cover,
                        ListingTypeName = l.ListingType?.Name
                    };
                }).ToList();

                // 4. Order by time favorited (desc)
                SavedPosts = vms
                    .OrderByDescending(vm => favOrder.TryGetValue(vm.ListingId, out var dt) ? dt : DateTime.MinValue)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LoadSavedPostsAsync failed for user {UserId}", userId);
                SavedPosts = new();
            }
        }

        private async Task LoadTransactionHistoryAsync(long userId)
        {
            try
            {
                // Placeholder implementation
                TransactionHistory = new List<TransactionHistory>();
                _logger.LogInformation("Transaction history loaded for user {UserId}", userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading transaction history for user {UserId}", userId);
                TransactionHistory = new List<TransactionHistory>();
            }
        }

        private async Task LoadNotificationsAsync(long userId)
        {
            try
            {
                // Placeholder implementation
                Notifications = new List<TimTroProMaxApplication.Models.Notification>();
                _logger.LogInformation("Notifications loaded for user {UserId}", userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading notifications for user {UserId}", userId);
                Notifications = new List<TimTroProMaxApplication.Models.Notification>();
            }
        }

        private bool TryGetUserId(out long userId)
        {
            userId = 0;

            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && long.TryParse(userIdClaim.Value, out userId))
                {
                    _logger.LogInformation("Found user ID {UserId} in claim type {ClaimType}", userId, ClaimTypes.NameIdentifier);
                    return true;
                }

                // Try alternative claim types
                var subClaim = User.FindFirst("sub");
                if (subClaim != null && long.TryParse(subClaim.Value, out userId))
                {
                    _logger.LogInformation("Found user ID {UserId} in claim type 'sub'", userId);
                    return true;
                }

                var idClaim = User.FindFirst("id");
                if (idClaim != null && long.TryParse(idClaim.Value, out userId))
                {
                    _logger.LogInformation("Found user ID {UserId} in claim type 'id'", userId);
                    return true;
                }

                _logger.LogWarning("Could not find user ID in any claim type");
                _logger.LogInformation("Available claims: {Claims}", 
                    string.Join(", ", User.Claims.Select(c => $"{c.Type}={c.Value}")));

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting user ID from claims");
                return false;
            }
        }

        private async Task UpdateUserClaimsAsync(BusinessObjects.Models.User user)
        {
            try
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                // Add phone claim if available
                if (!string.IsNullOrEmpty(user.Phone))
                {
                    claims.Add(new Claim("Phone", user.Phone));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
                    new ClaimsPrincipal(claimsIdentity), authProperties);

                _logger.LogInformation("User claims updated for user {UserId}", user.UserId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user claims for user {UserId}", user.UserId);
            }
        }


        [BindProperty]
        [FromForm]
        public string FullName { get; set; } = string.Empty;
        
        [BindProperty]
        [FromForm]
        public string? Phone { get; set; }

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostUpdateProfile()
        {
            try
            {
                _logger.LogInformation("=== UpdateProfile Handler Called ===");
                
                // Read data directly from Request.Form
                var fullName = Request.Form["FullName"].FirstOrDefault() ?? string.Empty;
                var phone = Request.Form["Phone"].FirstOrDefault();
                
                _logger.LogInformation("FullName from Request.Form: {FullName}", fullName);
                _logger.LogInformation("Phone from Request.Form: {Phone}", phone ?? "null");
                _logger.LogInformation("FullName from BindProperty: {FullName}", FullName);
                _logger.LogInformation("Phone from BindProperty: {Phone}", Phone ?? "null");
                _logger.LogInformation("ModelState.IsValid: {IsValid}", ModelState.IsValid);

                // Log ModelState errors
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState is invalid. Errors:");
                    foreach (var key in ModelState.Keys)
                    {
                        var entry = ModelState[key];
                        foreach (var error in entry.Errors)
                        {
                            _logger.LogWarning("Key: {Key}, Error: {Error}", key, error.ErrorMessage);
                        }
                    }
                }

                // Check if user is authenticated
                var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
                _logger.LogInformation("User authenticated: {IsAuthenticated}", isAuthenticated);
                
                if (!isAuthenticated)
                {
                    _logger.LogWarning("User is not authenticated, cannot update profile");
                    return new JsonResult(new { success = false, message = "Bạn cần đăng nhập để cập nhật thông tin" });
                }

                // Get user ID from claims
                if (!TryGetUserId(out long userId))
                {
                    _logger.LogWarning("Could not find user ID in claims");
                    return new JsonResult(new { success = false, message = "Không thể xác định người dùng" });
                }

                // Update user directly in database
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found in database for user {UserId}", userId);
                    return new JsonResult(new { success = false, message = "Không tìm thấy người dùng" });
                }

                _logger.LogInformation("Updating user {UserId} directly in database", userId);
                _logger.LogInformation("Old FullName: {OldFullName}, New FullName: {NewFullName}", user.FullName, fullName);
                _logger.LogInformation("Old Phone: {OldPhone}, New Phone: {NewPhone}", user.Phone, phone);

                // Update user properties
                user.FullName = fullName;
                user.Phone = phone;

                // Save changes
                await _context.SaveChangesAsync();
                
                // Update claims in cookie
                await UpdateUserClaimsAsync(user);
                
                _logger.LogInformation("Profile updated successfully for user {UserId} in database", userId);
                return new JsonResult(new { success = true, message = "Cập nhật thông tin thành công!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateProfile failed");
                return new JsonResult(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }




    }
}