using System.Diagnostics;

namespace HTQL_DU_LICH.Models
{
    public class Itinerary
    {
        public int ItineraryId { get; set; }

        public int TripId { get; set; }

        public DateTime Date { get; set; }

        public Trip? Trip { get; set; }

        public ICollection<Activity>? Activities { get; set; }
    }
}