using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TimTroProMaxApplication.Models;
using TimTroProMaxApplication.Services;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace TimTroProMaxApplication.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        private readonly IPasswordService _passwordService;
        private readonly IEmailService _emailService;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(TimTroProMaxContext context, IPasswordService passwordService, 
            IEmailService emailService, ILogger<RegisterModel> logger)
        {
            _context = context;
            _passwordService = passwordService;
            _emailService = emailService;
            _logger = logger;
        }

        [BindProperty]
        public RegisterRequest Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // Kiểm tra email đã tồn tại
                if (await _context.Users.AnyAsync(u => u.Email == Input.Email))
                {
                    ModelState.AddModelError(nameof(Input.Email), "Email đã được sử dụng");
                    return Page();
                }

                // Tạo user mới
                var user = new BusinessObjects.Models.User
                {
                    Email = Input.Email,
                    Password = _passwordService.HashPassword(Input.Password),
                    FullName = Input.FullName,
                    Phone = Input.Phone,
                    Role = "User",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    EmailVerificationToken = _passwordService.GenerateRandomToken()
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Gửi email xác thực
                var emailSent = await _emailService.SendVerificationEmailAsync(user.Email, user.EmailVerificationToken);
                
                if (emailSent)
                {
                    TempData["SuccessMessage"] = "Đăng ký thành công. Vui lòng kiểm tra email để xác thực tài khoản.";
                }
                else
                {
                    TempData["WarningMessage"] = "Đăng ký thành công nhưng không thể gửi email xác thực. Vui lòng liên hệ hỗ trợ.";
                }

                _logger.LogInformation("User registered successfully: {Email}", user.Email);
                return RedirectToPage("./Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for: {Email}", Input.Email);
                ModelState.AddModelError(string.Empty, "Lỗi hệ thống, vui lòng thử lại sau");
                return Page();
            }
        }
    }
}
