using System;

namespace BusinessObjects.Models
{
    public partial class Feedback
    {
        public long FeedbackId { get; set; }

        public long? UserId { get; set; }

        public string? Email { get; set; }

        public byte Rating { get; set; }

        public string? Message { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual User? User { get; set; }
    }
}