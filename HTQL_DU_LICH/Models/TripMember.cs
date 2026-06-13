namespace HTQL_DU_LICH.Models
{
    public class TripMember
    {
        public int TripMemberId { get; set; }

        public int TripId { get; set; }

        public int UserId { get; set; }

        public DateTime JoinDate { get; set; }

        public string Status { get; set; }

        public Trip? Trip { get; set; }

        public User? User { get; set; }
    }
}