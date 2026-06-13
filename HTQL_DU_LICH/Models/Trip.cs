using System.ComponentModel.DataAnnotations;

namespace HTQL_DU_LICH.Models
{
    public class Trip
    {
        public int TripId { get; set; }

        [Required]
        public string TripName { get; set; }

        public string Destination { get; set; }

        public decimal Budget { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int LeaderId { get; set; }

        public ICollection<TripMember>? TripMembers { get; set; }

        public ICollection<Expense>? Expenses { get; set; }

        public ICollection<TaskItem>? Tasks { get; set; }

        public ICollection<Itinerary>? Itineraries { get; set; }
    }
}