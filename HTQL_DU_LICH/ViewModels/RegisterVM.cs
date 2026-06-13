using System.ComponentModel.DataAnnotations;

namespace HTQL_DU_LICH.ViewModels
{
    public class RegisterVM
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string ConfirmPassword { get; set; } = string.Empty;

        // Đây là dòng bị thiếu khiến báo lỗi
        [Required]
        public string FullName { get; set; } = string.Empty;

        // Vai trò chọn khi đăng ký: "User" hoặc "Admin"
        public string Role { get; set; } = "User";
    }
}