using System.ComponentModel.DataAnnotations;

namespace HTQL_DU_LICH.Models
{
    // Kho địa điểm tham quan dùng chung (Admin quản lý)
    public class Place
    {
        public int PlaceId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên địa điểm")]
        [Display(Name = "Tên địa điểm")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập thành phố/tỉnh")]
        [Display(Name = "Thành phố / Tỉnh")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ chi tiết")]
        public string? Address { get; set; }

        [Display(Name = "Loại hình")]
        // VD: Biển, Núi, Di tích, Ẩm thực, Vui chơi, Tâm linh...
        public string Category { get; set; } = "Khác";

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Ảnh (URL)")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Giá vé ước tính (đ)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá vé không hợp lệ")]
        public decimal EstimatedPrice { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Các lần địa điểm này được thêm vào chuyến đi
        public ICollection<TripPlace>? TripPlaces { get; set; }
    }
}
