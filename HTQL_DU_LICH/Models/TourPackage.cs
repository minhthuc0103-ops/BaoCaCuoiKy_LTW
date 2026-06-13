using System.ComponentModel.DataAnnotations;

namespace HTQL_DU_LICH.Models
{
    // Gói tour theo tỉnh/thành. Admin tạo, user đăng ký.
    public class TourPackage
    {
        [Key]
        public int PackageId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành")]
        [Display(Name = "Tỉnh / Thành phố")]
        public string City { get; set; } = string.Empty;   // VD: Đà Nẵng, Hà Nội, Huế

        [Required(ErrorMessage = "Vui lòng nhập tên gói")]
        [Display(Name = "Tên gói tour")]
        public string Name { get; set; } = string.Empty;    // VD: "Đà Nẵng cao cấp 3N2Đ"

        [Display(Name = "Giá / người (đ)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá không hợp lệ")]
        public decimal PricePerPerson { get; set; }

        [Display(Name = "Thời lượng")]
        public string DurationText { get; set; } = "3N2Đ";  // VD: 3 ngày 2 đêm

        [Display(Name = "Khách sạn")]
        public string? Hotel { get; set; }

        [Display(Name = "Các địa điểm trong gói")]
        // VD: "Bà Nà Hills, Hội An, Cầu Rồng, Ngũ Hành Sơn"
        public string? IncludedPlaces { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Ảnh (URL)")]
        public string? ImageUrl { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<Booking>? Bookings { get; set; }
    }
}
