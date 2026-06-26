using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class Order
{
    public long OrderId { get; set; }

    public long UserId { get; set; }

    public int PackageId { get; set; }

    public long? TransactionId { get; set; }

    public int Quantity { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Gateway { get; set; }

    public string? TxnRef { get; set; }

    public string? Currency { get; set; }

    public string? Description { get; set; }

    public string? PackageNameSnapshot { get; set; }

    public decimal? PackagePriceSnapshot { get; set; }

    public int? PackageDurationDaysSnapshot { get; set; }

    public virtual Package Package { get; set; } = null!;

    public virtual Transaction? Transaction { get; set; }

    public virtual User User { get; set; } = null!;
}
