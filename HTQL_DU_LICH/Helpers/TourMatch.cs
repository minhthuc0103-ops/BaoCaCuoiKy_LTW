using HTQL_DU_LICH.Models;

namespace HTQL_DU_LICH.Helpers
{
    public static class TourMatch
    {
        // Danh sách sở thích du lịch để chọn
        public static readonly string[] AllInterests =
        {
            "Phượt", "Nghỉ dưỡng", "Check-in sống ảo", "Leo núi",
            "Cắm trại", "Ẩm thực", "Trekking", "Biển", "Văn hóa"
        };

        public static List<string> Split(string? csv) =>
            string.IsNullOrWhiteSpace(csv)
                ? new List<string>()
                : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

        // Tính ĐỘ PHÙ HỢP giữa 2 bài đăng (0-100%)
        // Điểm đến 40% + Thời gian 30% + Ngân sách 20% + Sở thích 10%
        public static int Score(TourPost a, TourPost b)
        {
            int score = 0;

            // 1) Điểm đến (40)
            if (!string.IsNullOrWhiteSpace(a.Destination) &&
                string.Equals(a.Destination.Trim(), b.Destination.Trim(), StringComparison.OrdinalIgnoreCase))
                score += 40;

            // 2) Thời gian (30) - ngày đi càng gần càng cao
            var dayDiff = Math.Abs((a.StartDate.Date - b.StartDate.Date).TotalDays);
            if (dayDiff <= 3) score += 30;
            else if (dayDiff <= 7) score += 20;
            else if (dayDiff <= 14) score += 10;

            // 3) Ngân sách (20) - 2 khoảng giá có giao nhau
            bool overlap = a.BudgetMin <= b.BudgetMax && b.BudgetMin <= a.BudgetMax;
            if (overlap) score += 20;

            // 4) Sở thích (10) - theo độ trùng (Jaccard)
            var ia = Split(a.Interests);
            var ib = Split(b.Interests);
            if (ia.Any() && ib.Any())
            {
                int inter = ia.Intersect(ib, StringComparer.OrdinalIgnoreCase).Count();
                int union = ia.Union(ib, StringComparer.OrdinalIgnoreCase).Count();
                if (union > 0) score += (int)Math.Round(10.0 * inter / union);
            }

            return Math.Min(score, 100);
        }
    }
}