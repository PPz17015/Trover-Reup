using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using TimTroProMaxApplication.Models;
using TimTroProMaxApplication.Services;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace TimTroProMaxApplication.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(TimTroProMaxContext context, IPasswordService passwordService, ILogger<LoginModel> logger)
        {
            _context = context;
            _passwordService = passwordService;
            _logger = logger;
        }

        [BindProperty]
        public LoginRequest Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // Tìm user theo email hoặc phone
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == Input.EmailOrPhone || u.Phone == Input.EmailOrPhone);

                if (user == null || !_passwordService.VerifyPassword(Input.Password, user.Password))
                {
                    ModelState.AddModelError(string.Empty, "Email/số điện thoại hoặc mật khẩu không đúng");
                    return Page();
                }

                if (!user.IsActive)
                {
                    ModelState.AddModelError(string.Empty, "Tài khoản đã bị khóa");
                    return Page();
                }

                if (user.EmailVerifiedAt == null)
                {
                    ModelState.AddModelError(string.Empty, "Vui lòng xác thực email trước khi đăng nhập");
                    return Page();
                }

                // Tạo claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = Input.RememberMe,
                    ExpiresUtc = Input.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddDays(1)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
                    new ClaimsPrincipal(claimsIdentity), authProperties);

                _logger.LogInformation("User logged in successfully: {Email}", user.Email);

                // Redirect về trang được yêu cầu hoặc trang chủ
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                return RedirectToPage("/Home/Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for: {Email}", Input.EmailOrPhone);
                ModelState.AddModelError(string.Empty, "Lỗi hệ thống, vui lòng thử lại sau");
                return Page();
            }
        }
    }
}
