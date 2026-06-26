using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class ListingReport
{
    public long ReportId { get; set; }

    public long ListingId { get; set; }

    public long? ReporterId { get; set; }

    public string Reason { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public string? AdminNote { get; set; }

    public virtual Listing Listing { get; set; } = null!;

    public virtual User? Reporter { get; set; }
}
