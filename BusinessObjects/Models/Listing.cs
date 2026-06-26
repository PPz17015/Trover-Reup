using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class Listing
{
    public long ListingId { get; set; }

    public long OwnerId { get; set; }

    public byte ListingTypeId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public decimal AreaM2 { get; set; }

    public int? ProvinceId { get; set; }

    public int? WardId { get; set; }

    public string? StreetAddress { get; set; }

    public byte? MaxOccupants { get; set; }

    public string? GenderPref { get; set; }

    public decimal? ElectricityPrice { get; set; }

    public decimal? WaterPrice { get; set; }

    public bool InternetIncluded { get; set; }

    public bool PetAllowed { get; set; }

    public bool Furnished { get; set; }

    public DateOnly? AvailableFrom { get; set; }

    public DateTime? ExpireAt { get; set; }

    public string Status { get; set; } = null!;

    public string? AdminNote { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsVip { get; set; }

    public bool IsHot { get; set; }

    public DateTime? VipExpiresAt { get; set; }

    public DateTime? HotExpiresAt { get; set; }

    public int Priority { get; set; }

    public string? Tags { get; set; }

    public string? VideoUrl { get; set; }

    public virtual ICollection<ListingImage> ListingImages { get; set; } = new List<ListingImage>();

    public virtual ICollection<ListingReport> ListingReports { get; set; } = new List<ListingReport>();

    public virtual ListingType ListingType { get; set; } = null!;

    public virtual User Owner { get; set; } = null!;

    public virtual Province? Province { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<UserFavorite> UserFavorites { get; set; } = new List<UserFavorite>();

    public virtual Ward? Ward { get; set; }

    public virtual ICollection<Amenity> Amenities { get; set; } = new List<Amenity>();
}
