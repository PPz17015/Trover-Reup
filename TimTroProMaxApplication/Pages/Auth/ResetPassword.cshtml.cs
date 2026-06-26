using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TimTroProMaxApplication.Models;
using TimTroProMaxApplication.Services;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace TimTroProMaxApplication.Pages.Auth
{
    public class ResetPasswordModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<ResetPasswordModel> _logger;

        public ResetPasswordModel(TimTroProMaxContext context, IPasswordService passwordService, 
            ILogger<ResetPasswordModel> logger)
        {
            _context = context;
            _passwordService = passwordService;
            _logger = logger;
        }

        [BindProperty]
        public ResetPasswordRequest Input { get; set; } = new();

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public void OnGet(string? token = null)
        {
            if (string.IsNullOrEmpty(token))
            {
                ErrorMessage = "Token không hợp lệ hoặc đã hết hạn.";
                return;
            }

            Input.Token = token;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // Kiểm tra token có hợp lệ và chưa hết hạn
                var user = await _context.Users.FirstOrDefaultAsync(u =>
                    u.PasswordResetToken == Input.Token &&
                    u.PasswordResetExpires > DateTime.UtcNow);

                if (user == null)
                {
                    ErrorMessage = "Token không hợp lệ hoặc đã hết hạn. Vui lòng thử lại.";
                    return Page();
                }

                // Cập nhật mật khẩu mới
                user.Password = _passwordService.HashPassword(Input.NewPassword);
                user.PasswordResetToken = null;
                user.PasswordResetExpires = null;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Password reset successfully for user: {Email}", user.Email);
                TempData["SuccessMessage"] = "Đặt lại mật khẩu thành công! Vui lòng đăng nhập với mật khẩu mới.";
                return RedirectToPage("./Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during reset password for token: {Token}", Input.Token);
                ErrorMessage = "Lỗi hệ thống, vui lòng thử lại sau";
                return Page();
            }
        }
    }
}
