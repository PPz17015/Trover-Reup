using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TimTroProMaxApplication.Services;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace TimTroProMaxApplication.Pages.Auth
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        private readonly IPasswordService _passwordService;
        private readonly IEmailService _emailService;
        private readonly ILogger<ForgotPasswordModel> _logger;

        public ForgotPasswordModel(TimTroProMaxContext context, IPasswordService passwordService, 
            IEmailService emailService, ILogger<ForgotPasswordModel> logger)
        {
            _context = context;
            _passwordService = passwordService;
            _emailService = emailService;
            _logger = logger;
        }

        [BindProperty]
        public ForgotPasswordInput Input { get; set; } = new();

        public string? SuccessMessage { get; set; }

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
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Input.Email);
                if (user == null)
                {
                    // Không tiết lộ thông tin user có tồn tại hay không
                    SuccessMessage = "Nếu email tồn tại trong hệ thống, bạn sẽ nhận được email khôi phục mật khẩu.";
                    ModelState.Clear();
                    return Page();
                }

                // Tạo token reset password
                user.PasswordResetToken = _passwordService.GenerateRandomToken();
                user.PasswordResetExpires = DateTime.UtcNow.AddHours(1);
                await _context.SaveChangesAsync();

                // Gửi email reset password
                var emailSent = await _emailService.SendPasswordResetEmailAsync(Input.Email, user.PasswordResetToken);
                
                if (emailSent)
                {
                    SuccessMessage = "Đã gửi email khôi phục mật khẩu. Vui lòng kiểm tra hộp thư của bạn.";
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Không thể gửi email khôi phục. Vui lòng thử lại sau.");
                }

                _logger.LogInformation("Password reset email sent to: {Email}", Input.Email);
                ModelState.Clear();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during forgot password for: {Email}", Input.Email);
                ModelState.AddModelError(string.Empty, "Lỗi hệ thống, vui lòng thử lại sau");
            }

            return Page();
        }
    }

    public class ForgotPasswordInput
    {
        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;
    }
}
