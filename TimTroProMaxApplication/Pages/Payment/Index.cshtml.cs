using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TimTroProMaxApplication.Services;
using Microsoft.AspNetCore.Antiforgery;

namespace TimTroProMaxApplication.Pages.Payment
{
	[Authorize]
	public class IndexModel : PageModel
	{
		private readonly TimTroProMaxContext _db;
		private readonly IVnpayService _vnpay;
		private readonly IConfiguration _config;
		private readonly ILogger<IndexModel> _logger;

		public IndexModel(TimTroProMaxContext db, IVnpayService vnpay, IConfiguration config, ILogger<IndexModel> logger)
		{
			_db = db;
			_vnpay = vnpay;
			_config = config;
			_logger = logger;
		}

		public IList<Package> Packages { get; set; } = new List<Package>();
		public bool HasActiveVip { get; set; } = false;
		public bool IsSpecialPromotionPeriod { get; set; } = false;
		public string? SpecialVipMessage { get; set; }

		public async Task OnGet()
		{
			Packages = await _db.Packages.Where(p => p.IsActive).OrderBy(p => p.Price).ToListAsync();
			
			// Kiá»ƒm tra VIP status vÃ  táº·ng gÃ³i VIP Ä‘áº·c biá»‡t
			await CheckVipStatusAndGiftSpecialPackage();
		}

		private async Task CheckVipStatusAndGiftSpecialPackage()
		{
			if (!User.Identity?.IsAuthenticated ?? true) return;
			
			var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
			if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
				return;

			// Kiá»ƒm tra xem user Ä‘Ã£ cÃ³ VIP active chÆ°a
			var activeVip = await _db.UserVips
				.Where(v => v.UserId == userId && v.IsActive && v.ExpiresAt > DateTime.UtcNow)
				.FirstOrDefaultAsync();

			HasActiveVip = activeVip != null;

			// Náº¿u Ä‘Ã£ cÃ³ VIP thÃ¬ khÃ´ng cáº§n táº·ng
			if (HasActiveVip) return;

			// Kiá»ƒm tra ngÃ y hiá»‡n táº¡i cÃ³ trong khoáº£ng 28/9 - 5/10/2025 khÃ´ng
			var now = DateTime.UtcNow;
			var startDate = new DateTime(2025, 9, 28);
			var endDate = new DateTime(2025, 10, 5, 23, 59, 59);

			IsSpecialPromotionPeriod = now >= startDate && now <= endDate;

			if (IsSpecialPromotionPeriod)
			{
				// Táº·ng gÃ³i VIP 1 tuáº§n Ä‘áº·c biá»‡t
				await GiftSpecialVipPackage(userId);
			}
		}

		private async Task GiftSpecialVipPackage(long userId)
		{
			try
			{
				// Táº¡o gÃ³i VIP Ä‘áº·c biá»‡t 1 tuáº§n (7 ngÃ y)
				var specialVipPackage = new UserVip
				{
					UserId = userId,
					PackageId = 0, // GÃ³i Ä‘áº·c biá»‡t khÃ´ng cÃ³ PackageId
					ActivatedAt = DateTime.UtcNow,
					ExpiresAt = DateTime.UtcNow.AddDays(7), // 1 tuáº§n
					IsActive = true,
					OrderId = null,
					TransactionId = null,
					PackageName = "VIP Äáº·c Biá»‡t 1 Tuáº§n",
					DurationDays = 7,
					CreatedAt = DateTime.UtcNow
				};

				_db.UserVips.Add(specialVipPackage);
				await _db.SaveChangesAsync();

				SpecialVipMessage = "ðŸŽ‰ ChÃºc má»«ng! Báº¡n Ä‘Ã£ Ä‘Æ°á»£c táº·ng gÃ³i VIP Ä‘áº·c biá»‡t 1 tuáº§n miá»…n phÃ­!";
				HasActiveVip = true; // Cáº­p nháº­t status sau khi táº·ng
			}
			catch (Exception ex)
			{
				// Log error náº¿u cáº§n
				_logger.LogError(ex, "Error gifting special VIP package for user {UserId}.", userId);
			}
		}

		public class CreateOrderInput { public int PackageId { get; set; } }

		public async Task<IActionResult> OnPostCreateOrder([FromForm] CreateOrderInput input)
		{
			if (!User.Identity?.IsAuthenticated ?? true) return Challenge();
			var userId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
			var pkg = await _db.Packages.FirstOrDefaultAsync(p => p.PackageId == input.PackageId && p.IsActive);
			if (pkg == null) return BadRequest("GÃ³i khÃ´ng tá»“n táº¡i");

			var txnRef = $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}{userId}";
			var order = new Order
			{
				UserId = userId,
				PackageId = pkg.PackageId,
				Quantity = 1,
				TotalAmount = pkg.Price,
				Status = "pending",
				CreatedAt = DateTime.UtcNow,
				Gateway = "vnpay",
				TxnRef = txnRef,
				Currency = "VND",
				Description = $"Mua gÃ³i {pkg.Name}",
				PackageNameSnapshot = pkg.Name,
				PackagePriceSnapshot = pkg.Price,
				PackageDurationDaysSnapshot = pkg.DurationDays
			};
			_db.Orders.Add(order);
			await _db.SaveChangesAsync();

			var vnp = _config.GetSection("Vnpay");
			var returnUrl = vnp["PaymentBackReturnUrl"] ?? string.Empty;
			var tmnCode = vnp["TmnCode"] ?? string.Empty;

			// VNPAY requires specific parameter order and format
			var timeZoneById = TimeZoneInfo.FindSystemTimeZoneById(_config["TimeZoneId"] ?? "SE Asia Standard Time");
			var timeNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZoneById);
			var createDate = timeNow.ToString("yyyyMMddHHmmss");
			var expireDate = timeNow.AddMinutes(30).ToString("yyyyMMddHHmmss");
			var amount = ((long)(order.TotalAmount * 100)).ToString();
			var ipAddr = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

			var parameters = new Dictionary<string, string>
			{
				["vnp_Version"] = "2.1.0",
				["vnp_Command"] = "pay",
				["vnp_TmnCode"] = tmnCode,
				["vnp_Amount"] = amount,
				["vnp_CreateDate"] = createDate,
				["vnp_CurrCode"] = "VND",
				["vnp_IpAddr"] = ipAddr,
				["vnp_Locale"] = "vn",
				["vnp_OrderInfo"] = order.Description ?? $"Order {order.OrderId}",
				["vnp_OrderType"] = "other",
				["vnp_ReturnUrl"] = returnUrl,
				["vnp_TxnRef"] = order.TxnRef!,
				["vnp_ExpireDate"] = expireDate
			};

			var payUrl = _vnpay.BuildPaymentUrl(parameters);
			return Redirect(payUrl);
		}

		[IgnoreAntiforgeryToken]
		public async Task<IActionResult> OnPostCreateOrderAjax([FromBody] CreateOrderInput input)
		{
			try
			{
				
				if (!User.Identity?.IsAuthenticated ?? true) 
				{
					return new JsonResult(new { success = false, message = "Unauthenticated" });
				}
				
				var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
				if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
				{
					return new JsonResult(new { success = false, message = "Invalid user" });
				}
				
				var pkg = await _db.Packages.FirstOrDefaultAsync(p => p.PackageId == input.PackageId && p.IsActive);
				if (pkg == null) 
				{
					return new JsonResult(new { success = false, message = "GÃ³i khÃ´ng tá»“n táº¡i" });
				}

				var txnRef = $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}{userId}";
				var order = new Order
				{
					UserId = userId,
					PackageId = pkg.PackageId,
					Quantity = 1,
					TotalAmount = pkg.Price,
					Status = "pending",
					CreatedAt = DateTime.UtcNow,
					Gateway = "vnpay",
					TxnRef = txnRef,
					Currency = "VND",
					Description = $"Mua gÃ³i {pkg.Name}",
					PackageNameSnapshot = pkg.Name,
					PackagePriceSnapshot = pkg.Price,
					PackageDurationDaysSnapshot = pkg.DurationDays
				};
				_db.Orders.Add(order);
				await _db.SaveChangesAsync();

				var vnp = _config.GetSection("Vnpay");
				var returnUrl = vnp["PaymentBackReturnUrl"] ?? string.Empty;
				var tmnCode = vnp["TmnCode"] ?? string.Empty;

				// VNPAY requires specific parameter order and format
				var timeZoneById = TimeZoneInfo.FindSystemTimeZoneById(_config["TimeZoneId"] ?? "SE Asia Standard Time");
				var timeNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZoneById);
				var createDate = timeNow.ToString("yyyyMMddHHmmss");
				var expireDate = timeNow.AddMinutes(30).ToString("yyyyMMddHHmmss");
				var amount = ((long)(order.TotalAmount * 100)).ToString();
				var ipAddr = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
				
				var parameters = new Dictionary<string, string>
				{
					["vnp_Version"] = "2.1.0",
					["vnp_Command"] = "pay",
					["vnp_TmnCode"] = tmnCode,
					["vnp_Amount"] = amount,
					["vnp_CreateDate"] = createDate,
					["vnp_CurrCode"] = "VND",
					["vnp_IpAddr"] = ipAddr,
					["vnp_Locale"] = "vn",
					["vnp_OrderInfo"] = order.Description ?? $"Order {order.OrderId}",
					["vnp_OrderType"] = "other",
					["vnp_ReturnUrl"] = returnUrl,
					["vnp_TxnRef"] = order.TxnRef!,
					["vnp_ExpireDate"] = expireDate
				};

				var payUrl = _vnpay.BuildPaymentUrl(parameters);
				
				return new JsonResult(new { success = true, payUrl, txnRef = order.TxnRef });
			}
			catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating VNPAY order.");
                return new JsonResult(new { success = false, message = "Loi he thong, vui long thu lai." });
            }
		}
	}
}

