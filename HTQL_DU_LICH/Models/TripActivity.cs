namespace HTQL_DU_LICH.Models
{
    public class TripActivity
    {
        public int TripActivityId { get; set; }

        public int ItineraryId { get; set; }

        public string Location { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public Itinerary? Itinerary { get; set; }
    }
}