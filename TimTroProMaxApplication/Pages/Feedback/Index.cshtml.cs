using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace TimTroProMaxApplication.Pages.Feedback
{
    public class IndexModel : PageModel
    {
        private readonly TimTroProMaxContext _context;
        public IndexModel(TimTroProMaxContext context) => _context = context;

        public IReadOnlyList<BusinessObjects.Models.Feedback> Feedbacks { get; private set; } = Array.Empty<BusinessObjects.Models.Feedback>();
        public int TotalCount { get; private set; }
        public double AvgRating { get; private set; }

        // Thông tin đăng nhập để khóa email và hiển thị tên
        public bool IsAuthenticated { get; private set; }
        public string? CurrentUserEmail { get; private set; }
        public string? CurrentUserName { get; private set; }
        public long? CurrentUserId { get; private set; }

        public class InputModel
        {
            [Range(1, 5, ErrorMessage = "Vui lòng chọn số sao từ 1 đến 5.")]
            public byte Rating { get; set; }

            [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
            public string? Email { get; set; }

            [MaxLength(1000, ErrorMessage = "Nội dung tối đa 1000 ký tự.")]
            public string? Message { get; set; }
        }

        [BindProperty]
        public InputModel? Input { get; set; }

        public async Task OnGetAsync()
        {
            BindUser();
            await LoadPageAsync();

            // Prefill email khi đã đăng nhập (field sẽ disabled ở UI)
            if (IsAuthenticated)
            {
                Input ??= new InputModel();
                Input.Email = CurrentUserEmail;
            }
        }

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostAsync()
        {
            BindUser();

            if (Input == null || !ModelState.IsValid)
            {
                await LoadPageAsync();
                TempData["fb_err"] = "Vui lòng kiểm tra lại thông tin.";
                return Page();
            }

            var entity = new BusinessObjects.Models.Feedback
            {
                UserId = CurrentUserId,
                Email = IsAuthenticated
                        ? CurrentUserEmail
                        : (string.IsNullOrWhiteSpace(Input.Email) ? null : Input.Email.Trim()),
                Rating = Input.Rating,
                Message = string.IsNullOrWhiteSpace(Input.Message) ? null : Input.Message.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Feedbacks.Add(entity);
            await _context.SaveChangesAsync();

            TempData["fb_ok"] = "Cảm ơn bạn! Phản hồi của bạn đã được ghi nhận.";
            return RedirectToPage();
        }

        private void BindUser()
        {
            IsAuthenticated = User.Identity?.IsAuthenticated == true;
            if (IsAuthenticated)
            {
                var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (long.TryParse(idStr, out var uid)) CurrentUserId = uid;
                CurrentUserEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                CurrentUserName = User.Identity?.Name;
            }
        }

        private async Task LoadPageAsync()
        {
            TotalCount = await _context.Feedbacks.AsNoTracking().CountAsync();
            AvgRating = TotalCount == 0
                ? 0
                : Math.Round(await _context.Feedbacks.AsNoTracking().AverageAsync(f => (double)f.Rating), 1);

            // Include User để hiển thị tên công khai
            Feedbacks = await _context.Feedbacks.AsNoTracking()
                .Include(f => f.User)
                .OrderByDescending(f => f.CreatedAt)
                .Take(20)
                .ToListAsync();

            Input ??= new InputModel { Rating = 5, Email = CurrentUserEmail };
        }
    }
}