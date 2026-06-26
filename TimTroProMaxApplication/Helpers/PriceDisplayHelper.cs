using BusinessObjects.Models;

namespace TimTroProMaxApplication.Helpers
{
    public static class PriceDisplayHelper
    {
        /// <summary>
        /// Xác định đơn vị giá dựa trên ListingTypeId
        /// ListingTypeId 1-4: tháng, ListingTypeId 5-6: ngày
        /// </summary>
        public static string GetPriceUnit(byte listingTypeId)
        {
            return listingTypeId >= 5 ? "ngày" : "tháng";
        }

        /// <summary>
        /// Xác định đơn vị giá dựa trên ListingType
        /// </summary>
        public static string GetPriceUnit(ListingType listingType)
        {
            return GetPriceUnit(listingType.ListingTypeId);
        }

        /// <summary>
        /// Tạo chuỗi hiển thị giá với đơn vị phù hợp
        /// </summary>
        public static string FormatPriceWithUnit(decimal price, byte listingTypeId)
        {
            var priceInMillions = Math.Round(price / 1_000_000, 1);
            var unit = GetPriceUnit(listingTypeId);
            return $"{priceInMillions} triệu/{unit}";
        }

        /// <summary>
        /// Tạo chuỗi hiển thị giá với đơn vị phù hợp từ ListingType
        /// </summary>
        public static string FormatPriceWithUnit(decimal price, ListingType listingType)
        {
            return FormatPriceWithUnit(price, listingType.ListingTypeId);
        }
    }
}
