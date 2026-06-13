namespace HTQL_DU_LICH.Models
{
    public class TaskItem
    {
        public int TaskItemId { get; set; }

        public int TripId { get; set; }

        public int AssignedTo { get; set; }

        public string Title { get; set; }

        public string Status { get; set; }

        public Trip? Trip { get; set; }
    }
}