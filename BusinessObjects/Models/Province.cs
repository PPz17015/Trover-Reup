using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class Province
{
    public int ProvinceId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Ward> Wards { get; set; } = new List<Ward>();

    public virtual ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
