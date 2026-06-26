using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class ListingImage
{
    public long ImageId { get; set; }

    public long ListingId { get; set; }

    public string Url { get; set; } = null!;

    public int SortOrder { get; set; }

    public bool IsCover { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Listing Listing { get; set; } = null!;
}
