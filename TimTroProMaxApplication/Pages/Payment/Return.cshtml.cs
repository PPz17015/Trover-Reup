using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TimTroProMaxApplication.Services;

namespace TimTroProMaxApplication.Pages.Payment
{
    [Authorize]
    public class ReturnModel : PageModel
    {
        private readonly TimTroProMaxContext _db;
        private readonly IVnpayService _vnpay;
        private readonly ILogger<ReturnModel> _logger;

        public ReturnModel(TimTroProMaxContext db, IVnpayService vnpay, ILogger<ReturnModel> logger)
        {
            _db = db;
            _vnpay = vnpay;
            _logger = logger;
        }

        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public string PaymentDate { get; set; } = string.Empty;
        public string ResponseCode { get; set; } = string.Empty;
        public string BankCode { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                
                // Initialize default values
                IsSuccess = false;
                Message = "Äang xá»­ lÃ½...";
                ErrorMessage = "";
                
                // Get all query parameters
                var queryCollection = Request.Query;

                // Extract key parameters
                var vnpResponseCode = queryCollection["vnp_ResponseCode"].FirstOrDefault() ?? "";
                var vnpTransactionStatus = queryCollection["vnp_TransactionStatus"].FirstOrDefault() ?? "";
                var vnpTxnRef = queryCollection["vnp_TxnRef"].FirstOrDefault() ?? "";
                var vnpAmount = queryCollection["vnp_Amount"].FirstOrDefault() ?? "";
                var vnpTransactionNo = queryCollection["vnp_TransactionNo"].FirstOrDefault() ?? "";
                var vnpBankCode = queryCollection["vnp_BankCode"].FirstOrDefault() ?? "";
                var vnpPayDate = queryCollection["vnp_PayDate"].FirstOrDefault() ?? "";
                var vnpSecureHash = queryCollection["vnp_SecureHash"].FirstOrDefault() ?? "";
                
                // Validate required parameters
                if (string.IsNullOrEmpty(vnpTxnRef))
                {
                    IsSuccess = false;
                    Message = "Thiáº¿u thÃ´ng tin giao dá»‹ch";
                    ErrorMessage = "Missing TxnRef";
                    return Page();
                }

                // Convert IQueryCollection to Dictionary for signature verification
                var queryDict = queryCollection.ToDictionary(kv => kv.Key, kv => kv.Value.ToString());
                
                // Verify signature
                var isValidSignature = _vnpay.VerifySignature(queryDict, vnpSecureHash);

                if (!isValidSignature)
                {
                    IsSuccess = false;
                    Message = "Chá»¯ kÃ½ khÃ´ng há»£p lá»‡!";
                    ErrorMessage = "Invalid signature";
                    return Page();
                }

                // Check if payment was successful
                IsSuccess = vnpResponseCode == "00" && vnpTransactionStatus == "00";

                if (IsSuccess)
                {
                    Message = "Thanh toÃ¡n thÃ nh cÃ´ng!";
                    
                    // Find the order
                    var order = await _db.Orders
                        .FirstOrDefaultAsync(o => o.TxnRef == vnpTxnRef);
                    
                    if (order != null)
                    {
                        
                        // Update order status
                        order.Status = "completed";
                        
                        // Store VNPAY TransactionNo in description (not in TransactionId field)
                        long transactionIdLong = 0;
                        if (long.TryParse(vnpTransactionNo, out transactionIdLong))
                        {
                            order.Description += $" | VNPAY TransactionNo: {transactionIdLong}";
                        }
                        
                        // Parse payment date and update order
                        if (DateTime.TryParseExact(vnpPayDate, "yyyyMMddHHmmss", null, 
                            System.Globalization.DateTimeStyles.None, out var paymentDate))
                        {
                            // Store payment date in description or create a custom field if needed
                            order.Description += $" | Paid: {paymentDate:yyyy-MM-dd HH:mm:ss}";
                        }
                        
                        // Create transaction record
                        var transaction = new Transaction
                        {
                            // TransactionId will be auto-generated (identity column)
                            UserId = order.UserId,
                            OrderId = order.OrderId.ToString(),
                            Amount = order.TotalAmount,
                            PaymentMethod = "VNPAY",
                            Status = "completed",
                            CreatedAt = DateTime.UtcNow,
                            CompletedAt = DateTime.UtcNow,
                            VnpTransactionNo = vnpTransactionNo,
                            VnpBankCode = vnpBankCode
                        };
                        _db.Transactions.Add(transaction);
                        
                        // Activate VIP for user - create UserVip record
                        UserVip? userVip = null;
                        var user = await _db.Users.FindAsync(order.UserId);
                        if (user != null)
                        {
                            var package = await _db.Packages.FindAsync(order.PackageId);
                            if (package != null)
                            {
                                var vipExpiresAt = DateTime.UtcNow.AddDays(package.DurationDays);
                                
                                // Create UserVip record
                                userVip = new UserVip
                                {
                                    UserId = order.UserId,
                                    PackageId = order.PackageId,
                                    ActivatedAt = DateTime.UtcNow,
                                    ExpiresAt = vipExpiresAt,
                                    IsActive = true,
                                    OrderId = order.OrderId,
                                    TransactionId = transactionIdLong, // VNPAY TransactionNo
                                    PackageName = package.Name,
                                    DurationDays = package.DurationDays,
                                    CreatedAt = DateTime.UtcNow
                                };
                                
                                _db.UserVips.Add(userVip);
                            }
                        }
                        
                        try
                        {
                            
                            // Save Order first
                            await _db.SaveChangesAsync();
                            
                            // Verify the save
                        }
                        catch (Exception dbEx)
                        {
                            _logger.LogError(dbEx, "Database save error while processing VNPAY return.");
                            
                            // Try to save Order only (without Transaction and UserVip)
                            try
                            {
                                _db.Transactions.Remove(transaction);
                                if (userVip != null)
                                {
                                    _db.UserVips.Remove(userVip);
                                }
                                await _db.SaveChangesAsync();
                            }
                            catch (Exception ex2)
                            {
                                _logger.LogError(ex2, "Fallback order save failed while processing VNPAY return.");
                            }
                        }
                        
                        // Set display properties
                        TransactionId = vnpTransactionNo; // Keep as string for display
                        OrderId = order.OrderId.ToString();
                        Amount = order.TotalAmount;
                        PackageName = order.PackageNameSnapshot ?? "Unknown";
                        ResponseCode = vnpResponseCode;
                        BankCode = vnpBankCode;
                        
                        // Parse payment date
                        if (DateTime.TryParseExact(vnpPayDate, "yyyyMMddHHmmss", null, 
                            System.Globalization.DateTimeStyles.None, out var payDate))
                        {
                            PaymentDate = payDate.ToString("dd/MM/yyyy HH:mm:ss");
                        }
                        else
                        {
                            PaymentDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        }
                    }
                    else
                    {
                        var allOrders = await _db.Orders.Take(5).ToListAsync();
                        foreach (var o in allOrders)
                        {
                        }
                        IsSuccess = false;
                        Message = "KhÃ´ng tÃ¬m tháº¥y Ä‘Æ¡n hÃ ng tÆ°Æ¡ng á»©ng.";
                        ErrorMessage = "Order not found";
                    }
                }
                else
                {
                    IsSuccess = false;
                    Message = $"Thanh toÃ¡n tháº¥t báº¡i. MÃ£ lá»—i VNPAY: {vnpResponseCode}";
                    ErrorMessage = GetErrorMessage(vnpResponseCode);
                    ResponseCode = vnpResponseCode;
                    
                    // Try to find order for display
                    var order = await _db.Orders
                        .FirstOrDefaultAsync(o => o.TxnRef == vnpTxnRef);
                    
                    if (order != null)
                    {
                        OrderId = order.OrderId.ToString();
                        Amount = order.TotalAmount;
                        PackageName = order.PackageNameSnapshot ?? "Unknown";
                    }
                    
                    PaymentDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment return.");
                IsSuccess = false;
                Message = "ÄÃ£ xáº£y ra lá»—i trong quÃ¡ trÃ¬nh xá»­ lÃ½ thanh toÃ¡n.";
                ErrorMessage = "Payment processing error";
            }

            return Page();
        }

        private string GetErrorMessage(string responseCode)
        {
            return responseCode switch
            {
                "00" => "Giao dá»‹ch thÃ nh cÃ´ng",
                "07" => "Trá»« tiá»n thÃ nh cÃ´ng. Giao dá»‹ch bá»‹ nghi ngá» (liÃªn quan tá»›i lá»«a Ä‘áº£o, giao dá»‹ch báº¥t thÆ°á»ng).",
                "09" => "Giao dá»‹ch khÃ´ng thÃ nh cÃ´ng do: Tháº»/TÃ i khoáº£n cá»§a khÃ¡ch hÃ ng chÆ°a Ä‘Äƒng kÃ½ dá»‹ch vá»¥ InternetBanking cá»§a ngÃ¢n hÃ ng.",
                "10" => "XÃ¡c thá»±c thÃ´ng tin tháº»/tÃ i khoáº£n cá»§a khÃ¡ch hÃ ng khÃ´ng Ä‘Ãºng quÃ¡ 3 láº§n",
                "11" => "ÄÃ£ háº¿t háº¡n chá» thanh toÃ¡n. Xin vui lÃ²ng thá»±c hiá»‡n láº¡i giao dá»‹ch.",
                "12" => "Giao dá»‹ch bá»‹ huá»· bá».",
                "24" => "Giao dá»‹ch khÃ´ng thÃ nh cÃ´ng do: KhÃ¡ch hÃ ng há»§y giao dá»‹ch",
                "51" => "Giao dá»‹ch khÃ´ng thÃ nh cÃ´ng do: TÃ i khoáº£n cá»§a quÃ½ khÃ¡ch khÃ´ng Ä‘á»§ sá»‘ dÆ° Ä‘á»ƒ thá»±c hiá»‡n giao dá»‹ch.",
                "65" => "Giao dá»‹ch khÃ´ng thÃ nh cÃ´ng do: TÃ i khoáº£n cá»§a QuÃ½ khÃ¡ch Ä‘Ã£ vÆ°á»£t quÃ¡ háº¡n má»©c giao dá»‹ch trong ngÃ y.",
                "75" => "NgÃ¢n hÃ ng thanh toÃ¡n Ä‘ang báº£o trÃ¬.",
                "79" => "Nháº­p sai máº­t kháº©u thanh toÃ¡n quÃ¡ sá»‘ láº§n quy Ä‘á»‹nh. Xin vui lÃ²ng thá»±c hiá»‡n láº¡i giao dá»‹ch.",
                "99" => "CÃ¡c lá»—i khÃ¡c (lá»—i cÃ²n láº¡i, khÃ´ng cÃ³ trong danh sÃ¡ch mÃ£ lá»—i Ä‘Ã£ liá»‡t kÃª)",
                _ => $"MÃ£ lá»—i khÃ´ng xÃ¡c Ä‘á»‹nh: {responseCode}"
            };
        }
    }
}

