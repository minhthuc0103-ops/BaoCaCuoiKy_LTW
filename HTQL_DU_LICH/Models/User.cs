using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HTQL_DU_LICH.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        // Đổi tên hoặc dùng chung thống nhất. 
        // Nếu muốn dùng Password thì đổi thành Password, ở đây tôi dùng PasswordHash
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string? Avatar { get; set; }

        // --- Hồ sơ cá nhân (bắt buộc trước khi đăng ký tour) ---
        [Display(Name = "Số điện thoại")]
        public string? Phone { get; set; }

        [Display(Name = "Số CCCD")]
        public string? Cccd { get; set; }

        [Display(Name = "Ảnh CCCD mặt trước")]
        public string? CccdFrontImage { get; set; }   // đường dẫn /uploads/cccd/...

        [Display(Name = "Ảnh CCCD mặt sau")]
        public string? CccdBackImage { get; set; }

        public string Role { get; set; } = "User";

        public ICollection<TripMember>? TripMembers { get; set; }

        // Hồ sơ đã đủ thông tin bắt buộc chưa?
        [NotMapped]
        public bool IsProfileComplete =>
            !string.IsNullOrWhiteSpace(Email) &&
            !string.IsNullOrWhiteSpace(Phone) &&
            !string.IsNullOrWhiteSpace(Cccd) &&
            !string.IsNullOrWhiteSpace(CccdFrontImage) &&
            !string.IsNullOrWhiteSpace(CccdBackImage);
    }
}