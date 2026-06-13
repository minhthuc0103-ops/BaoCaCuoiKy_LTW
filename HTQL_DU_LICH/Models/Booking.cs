namespace HTQL_DU_LICH.Models
{
    // Trạng thái đơn đăng ký tour
    public static class BookingStatus
    {
        public const string ChoThanhToan = "ChoThanhToan";     // mới đăng ký, chờ chuyển khoản
        public const string DaChuyenKhoan = "DaChuyenKhoan";   // user báo đã CK, chờ admin duyệt
        public const string DaXacNhan = "DaXacNhan";           // admin xác nhận thanh toán thành công
        public const string Huy = "Huy";

        public static string Label(string s) => s switch
        {
            ChoThanhToan => "Chờ thanh toán",
            DaChuyenKhoan => "Đã chuyển khoản (chờ duyệt)",
            DaXacNhan => "Đã xác nhận",
            Huy => "Đã hủy",
            _ => s
        };
    }

    // Đơn đăng ký tour của user
    public class Booking
    {
        public int BookingId { get; set; }

        public int UserId { get; set; }          // người đăng ký (không đặt FK, theo style dự án)

        public int PackageId { get; set; }
        public TourPackage? Package { get; set; }

        public int NumPeople { get; set; } = 1;  // số người đi

        public decimal TotalAmount { get; set; } // = giá/người * số người

        public string Status { get; set; } = BookingStatus.ChoThanhToan;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
