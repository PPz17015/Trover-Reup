using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TimTroProMaxApplication.Services;

namespace TimTroProMaxApplication.Pages.Payment
{
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    public class IpnModel : PageModel
    {
        private readonly TimTroProMaxContext _db;
        private readonly IVnpayService _vnpayService;

        public IpnModel(TimTroProMaxContext db, IVnpayService vnpayService)
        {
            _db = db;
            _vnpayService = vnpayService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var qs = HttpContext.Request.Query.ToDictionary(k => k.Key, v => v.Value.ToString());
            qs.TryGetValue("vnp_SecureHash", out var secureHash);
            bool valid = !string.IsNullOrEmpty(secureHash) && _vnpayService.VerifySignature(qs, secureHash);
            if (!valid)
            {
                return new JsonResult(new { RspCode = "97", Message = "Invalid signature" });
            }

            var txnRef = qs.GetValueOrDefault("vnp_TxnRef");
            var rspCode = qs.GetValueOrDefault("vnp_ResponseCode");
            var amountStr = qs.GetValueOrDefault("vnp_Amount");

            var order = await _db.Orders.FirstOrDefaultAsync(o => o.TxnRef == txnRef);
            if (order == null)
            {
                return new JsonResult(new { RspCode = "01", Message = "Order not found" });
            }

            // Log transaction
            var tx = new Transaction
            {
                UserId = order.UserId,
                OrderId = order.TxnRef ?? string.Empty,
                Amount = order.TotalAmount,
                PaymentMethod = "vnpay",
                Status = rspCode == "00" ? "success" : "failed",
                CreatedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow,
                VnpTransactionNo = qs.GetValueOrDefault("vnp_TransactionNo"),
                VnpBankCode = qs.GetValueOrDefault("vnp_BankCode")
            };
            _db.Transactions.Add(tx);

            if (rspCode == "00" && order.Status != "paid")
            {
                if (long.TryParse(amountStr, out var amountMinor) && (decimal)amountMinor / 100m == order.TotalAmount)
                {
                    order.Status = "paid";

                    // Apply VIP days
                    var now = DateTime.UtcNow;
                    var currentVip = await _db.UserVips.Where(u => u.UserId == order.UserId && u.ExpiresAt > now)
                        .OrderByDescending(u => u.ExpiresAt).FirstOrDefaultAsync();
                    var start = (currentVip?.ExpiresAt ?? now) > now ? currentVip!.ExpiresAt : now;
                    var end = start.AddDays(order.PackageDurationDaysSnapshot ?? 0);
                    _db.UserVips.Add(new UserVip
                    {
                        UserId = order.UserId,
                        PackageId = order.PackageId,
                        ActivatedAt = start,
                        ExpiresAt = end,
                        IsActive = true,
                        OrderId = order.OrderId,
                        PackageName = order.PackageNameSnapshot,
                        DurationDays = order.PackageDurationDaysSnapshot ?? 0,
                        CreatedAt = now
                    });
                    await _db.SaveChangesAsync();
                    return new JsonResult(new { RspCode = "00", Message = "Success" });
                }
                else
                {
                    return new JsonResult(new { RspCode = "04", Message = "Invalid amount" });
                }
            }

            await _db.SaveChangesAsync();
            return new JsonResult(new { RspCode = "00", Message = "Received" });
        }
    }
}


