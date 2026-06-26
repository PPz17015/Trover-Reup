using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class Transaction
{
    public long TransactionId { get; set; }

    public long UserId { get; set; }

    public string OrderId { get; set; } = null!;

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? PaymentData { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    // VNPAY essential fields only
    public string? VnpTransactionNo { get; set; }

    public string? VnpBankCode { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual User User { get; set; } = null!;
}
