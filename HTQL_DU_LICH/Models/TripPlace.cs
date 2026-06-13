namespace HTQL_DU_LICH.Models
{
    // Bảng nối: một địa điểm trong kho được thêm vào một chuyến đi cụ thể
    public class TripPlace
    {
        public int TripPlaceId { get; set; }

        public int TripId { get; set; }

        public int PlaceId { get; set; }

        // Người đã thêm địa điểm này vào chuyến đi
        public int AddedByUserId { get; set; }

        // Ghi chú riêng cho chuyến đi (vd: "Đi buổi sáng", "Mua vé trước")
        public string? Note { get; set; }

        // Thứ tự ưu tiên ghé thăm
        public int VisitOrder { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;

        public Trip? Trip { get; set; }

        public Place? Place { get; set; }
    }
}
