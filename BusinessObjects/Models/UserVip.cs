using System;

namespace BusinessObjects.Models;

public partial class UserVip
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public int PackageId { get; set; }
    public DateTime ActivatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public long? OrderId { get; set; }
    public long? TransactionId { get; set; }
    public string? PackageName { get; set; }
    public int DurationDays { get; set; }
    public DateTime CreatedAt { get; set; }
}