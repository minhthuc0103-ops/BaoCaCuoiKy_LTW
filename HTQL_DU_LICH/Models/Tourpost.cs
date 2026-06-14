using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HTQL_DU_LICH.Models
{
    // Bài đăng GHÉP TOUR: user đăng tìm bạn đồng hành
    public class TourPost
    {
        [Key]
        public int PostId { get; set; }

        public int CreatorUserId { get; set; }   // người tạo = trưởng đoàn

        [Required(ErrorMessage = "Nhập điểm đến")]
        [Display(Name = "Điểm đến")]
        public string Destination { get; set; } = string.Empty;

        [Display(Name = "Ngày đi")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Display(Name = "Số ngày")]
        [Range(1, 60, ErrorMessage = "Số ngày không hợp lệ")]
        public int NumDays { get; set; } = 3;

        [Display(Name = "Ngân sách tối thiểu (đ)")]
        public decimal BudgetMin { get; set; }

        [Display(Name = "Ngân sách tối đa (đ)")]
        public decimal BudgetMax { get; set; }

        [Display(Name = "Tổng số người (gồm bạn)")]
        [Range(2, 50, ErrorMessage = "Cần ít nhất 2 người")]
        public int NumPeopleNeeded { get; set; } = 2;

        [Display(Name = "Sở thích")]
        public string? Interests { get; set; }    // "Leo núi,Cắm trại"

        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }

        public string Status { get; set; } = "Open";   // Open / Closed
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<TourPostMember>? Members { get; set; }
    }
}