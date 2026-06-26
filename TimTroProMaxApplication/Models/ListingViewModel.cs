using System.ComponentModel.DataAnnotations;

namespace TimTroProMaxApplication.Models
{
    public class ListingViewModel
    {
        public int ListingId { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal AreaM2 { get; set; }
        public int VipRank { get; set; }
        public string? CoverImage { get; set; }
        public int ImageCount { get; set; }
        public string ProvinceName { get; set; } = "";
        public string WardName { get; set; } = "";
        public string OwnerName { get; set; } = "";
        public string OwnerPhone { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public byte ListingTypeId { get; set; }

        public decimal DisplayPriceMillions => Math.Round(Price / 1000000, 1);
        
        // Hiển thị giá theo đơn vị phù hợp (tháng cho loại 1-4, ngày cho loại 5-6)
        public string PriceUnit => ListingTypeId >= 5 ? "ngày" : "tháng";
        public string DisplayPriceWithUnit => $"{DisplayPriceMillions} triệu/{PriceUnit}";
    }
}
