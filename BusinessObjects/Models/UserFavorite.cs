using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class UserFavorite
{
    public long UserId { get; set; }

    public long ListingId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Listing Listing { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
