using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class Package
{
    public int PackageId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public int DurationDays { get; set; }

    public int MaxListings { get; set; }

    public string? Features { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
