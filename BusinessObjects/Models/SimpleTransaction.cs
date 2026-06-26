using System;

namespace BusinessObjects.Models;

public partial class SimpleTransaction
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long OrderId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    // Chỉ giữ những thông tin cần thiết
    public string? VnpTransactionNo { get; set; } // VNPAY TransactionNo để tracking
    public string? VnpBankCode { get; set; } // Ngân hàng thanh toán
}
