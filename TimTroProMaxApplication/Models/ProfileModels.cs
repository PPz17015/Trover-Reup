namespace TimTroProMaxApplication.Models
{
    public class PostedPost
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string StreetAddress { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Area { get; set; }
        public int Rooms { get; set; }
        public string Status { get; set; } = string.Empty; // active, pending, expired, rejected
        public bool IsVip { get; set; }
        public bool IsHot { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<string> Images { get; set; } = new();
        public string CoverImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int MaxOccupants { get; set; }
        public string ContactPhone { get; set; } = string.Empty;
        public string ListingType { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string Ward { get; set; } = string.Empty;
    }

    public class TransactionHistory
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty; // vip_purchase, vip_renewal, post_boost, refund
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty; // completed, pending, failed, cancelled
        public string PackageName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string TransactionCode { get; set; } = string.Empty;
        public DateTime? CompletedAt { get; set; }
    }

    public class Notification
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // info, success, warning, error, system
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ActionUrl { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty; // low, medium, high
    }
}
