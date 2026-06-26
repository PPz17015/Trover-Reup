using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class Ward
{
    public int WardId { get; set; }

    public int ProvinceId { get; set; }   // Thay DistrictId -> ProvinceId

    public string Name { get; set; } = null!;

    public virtual Province Province { get; set; } = null!;

    public virtual ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
