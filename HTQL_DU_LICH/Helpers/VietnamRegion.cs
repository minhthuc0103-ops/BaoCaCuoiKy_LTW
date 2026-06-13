namespace HTQL_DU_LICH.Helpers
{
    // Nhận diện MIỀN (Bắc/Trung/Nam) từ tên tỉnh/thành của địa điểm.
    // Dùng để ràng buộc: 1 chuyến đi chỉ nên trong cùng 1 miền.
    public static class VietnamRegion
    {
        private static readonly string[] Bac =
        {
            "hà nội","quảng ninh","hạ long","hải phòng","lào cai","sa pa","ninh bình",
            "hà giang","cao bằng","thái nguyên","nam định","hưng yên","vĩnh phúc","phú thọ",
            "lạng sơn","yên bái","điện biên","sơn la","hòa bình","bắc ninh","bắc giang",
            "hải dương","thái bình","hà nam","tuyên quang","bắc kạn","lai châu"
        };

        private static readonly string[] Trung =
        {
            "thanh hóa","nghệ an","hà tĩnh","quảng bình","quảng trị","huế","thừa thiên",
            "đà nẵng","quảng nam","hội an","quảng ngãi","bình định","quy nhơn","phú yên",
            "khánh hòa","nha trang","ninh thuận","bình thuận","phan thiết","lâm đồng","đà lạt",
            "đắk lắk","đắk nông","gia lai","kon tum","buôn ma thuột","tây nguyên"
        };

        private static readonly string[] Nam =
        {
            "hồ chí minh","sài gòn","tphcm","tp.hcm","cần thơ","an giang","châu đốc","đồng tháp",
            "tiền giang","mỹ tho","bến tre","trà vinh","vĩnh long","hậu giang","sóc trăng",
            "bạc liêu","cà mau","kiên giang","phú quốc","long an","tây ninh","bình dương",
            "bình phước","đồng nai","bà rịa","vũng tàu"
        };

        public static string Of(string? city)
        {
            if (string.IsNullOrWhiteSpace(city)) return "Khác";
            var c = city.ToLower();

            if (Bac.Any(k => c.Contains(k))) return "Miền Bắc";
            if (Trung.Any(k => c.Contains(k))) return "Miền Trung";
            if (Nam.Any(k => c.Contains(k))) return "Miền Nam";
            return "Khác";
        }
    }
}
