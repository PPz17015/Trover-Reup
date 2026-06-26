using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class ListingType
{
    public byte ListingTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
