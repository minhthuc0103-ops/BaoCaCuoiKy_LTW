namespace HTQL_DU_LICH.Models
{
    // Thành viên đã tham gia 1 bài ghép tour (người tạo cũng là 1 thành viên)
    public class TourPostMember
    {
        public int Id { get; set; }

        public int PostId { get; set; }
        public TourPost? Post { get; set; }

        public int UserId { get; set; }

        public DateTime JoinedDate { get; set; } = DateTime.Now;
    }
}