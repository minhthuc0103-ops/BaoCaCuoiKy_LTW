namespace HTQL_DU_LICH.ViewModels
{
    // Thẻ 1 tỉnh/thành ở trang "Địa điểm tham quan"
    public class CityCardVM
    {
        public string City { get; set; } = string.Empty;
        public int PackageCount { get; set; }
        public decimal MinPrice { get; set; }
        public string? ImageUrl { get; set; }
    }
}
