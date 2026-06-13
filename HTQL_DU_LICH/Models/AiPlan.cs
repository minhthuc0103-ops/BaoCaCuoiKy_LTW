namespace HTQL_DU_LICH.Models
{
    // Kết quả lộ trình do AI sinh ra
    public class AiPlanResult
    {
        public bool Success { get; set; } = true;
        public string? Error { get; set; }
        public string? RawText { get; set; } // dùng khi không parse được JSON

        public string? Summary { get; set; }
        public decimal TotalEstimatedCost { get; set; }
        public List<AiPlanDay> Days { get; set; } = new();
        public List<AiHotel> Hotels { get; set; } = new();
        public string? BudgetNote { get; set; }
    }

    public class AiPlanDay
    {
        public int Day { get; set; }
        public string? Title { get; set; }
        public List<AiStop> Stops { get; set; } = new();
    }

    public class AiStop
    {
        public string? Time { get; set; }
        public string? Place { get; set; }
        public string? Activity { get; set; }
        public decimal EstimatedCost { get; set; }
        public double DurationHours { get; set; }
    }

    public class AiHotel
    {
        public string? Name { get; set; }
        public string? Area { get; set; }
        public decimal PricePerNight { get; set; }
        public string? Note { get; set; }
    }

    // Dữ liệu người dùng nhập để yêu cầu AI
    public class AiPlanRequest
    {
        public string Destination { get; set; } = string.Empty;
        public int Days { get; set; } = 3;
        public decimal Budget { get; set; }
        public int People { get; set; } = 1;
        public string? Interests { get; set; }
        public int? TripId { get; set; }
        public List<string> ExistingPlaces { get; set; } = new();
    }
}
