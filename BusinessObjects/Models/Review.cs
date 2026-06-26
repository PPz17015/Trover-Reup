using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class Review
{
    public long ReviewId { get; set; }

    public long ListingId { get; set; }

    public long UserId { get; set; }

    public byte Rating { get; set; }

    public string? Comment { get; set; }

    public bool IsVerified { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Listing Listing { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
