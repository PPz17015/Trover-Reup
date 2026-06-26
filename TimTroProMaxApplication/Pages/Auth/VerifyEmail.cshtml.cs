using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace TimTroProMaxApplication.Pages.Auth
{
    public class VerifyEmailModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        private readonly ILogger<VerifyEmailModel> _logger;

        public VerifyEmailModel(TimTroProMaxContext context, ILogger<VerifyEmailModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(string? token = null)
        {
            if (string.IsNullOrEmpty(token))
            {
                IsSuccess = false;
                Message = "Token xác thực không hợp lệ";
                return Page();
            }

            try
            {
                _logger.LogInformation("Verifying email with token: {Token}", token);
                
                var user = await _context.Users.FirstOrDefaultAsync(u => u.EmailVerificationToken == token);
                if (user == null)
                {
                    IsSuccess = false;
                    Message = "Token xác thực không hợp lệ hoặc đã hết hạn";
                    _logger.LogWarning("Email verification failed for token: {Token}", token);
                    return Page();
                }

                // Xác thực email
                user.EmailVerifiedAt = DateTime.UtcNow;
                user.EmailVerificationToken = null;
                await _context.SaveChangesAsync();

                IsSuccess = true;
                Message = "Email đã được xác thực thành công! Bạn có thể đăng nhập ngay bây giờ.";
                _logger.LogInformation("Email verification successful for user: {Email}", user.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during email verification for token: {Token}", token);
                IsSuccess = false;
                Message = "Lỗi hệ thống, vui lòng thử lại sau";
            }

            return Page();
        }
    }
}
