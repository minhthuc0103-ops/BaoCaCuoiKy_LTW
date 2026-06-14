using HTQL_DU_LICH.Models;

namespace HTQL_DU_LICH.ViewModels
{
    // 1 bài đăng kèm % phù hợp và số thành viên hiện tại
    public class PostMatchVM
    {
        public TourPost Post { get; set; } = null!;
        public int? Score { get; set; }       // null = chưa có bài để so
        public int CurrentCount { get; set; } // số người đã tham gia
        public bool Joined { get; set; }       // viewer đã tham gia chưa
        public string CreatorName { get; set; } = "";
    }
}