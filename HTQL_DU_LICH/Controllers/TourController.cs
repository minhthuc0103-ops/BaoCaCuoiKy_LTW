using HTQL_DU_LICH.Data;
using HTQL_DU_LICH.Models;
using HTQL_DU_LICH.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQL_DU_LICH.Controllers
{
    // ĐĂNG KÝ TOUR (giao diện User)
    // Luồng: chọn tỉnh -> chọn gói -> đăng ký -> cổng thanh toán -> lịch sử
    public class TourController : BaseAppController
    {
        public TourController(AppDbContext context) : base(context) { }

        // Trang "Địa điểm tham quan": danh sách tỉnh/thành
        public IActionResult Index(string? keyword)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var query = _context.TourPackages.AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p => p.City.Contains(keyword));

            var cities = query
                .GroupBy(p => p.City)
                .Select(g => new CityCardVM
                {
                    City = g.Key,
                    PackageCount = g.Count(),
                    MinPrice = g.Min(x => x.PricePerPerson),
                    ImageUrl = g.OrderBy(x => x.PackageId).Select(x => x.ImageUrl).FirstOrDefault()
                })
                .OrderBy(c => c.City)
                .ToList();

            ViewBag.Keyword = keyword;
            return View(cities);
        }

        // Các gói tour trong 1 tỉnh/thành
        public IActionResult City(string city)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            if (string.IsNullOrWhiteSpace(city)) return RedirectToAction("Index");

            var packages = _context.TourPackages
                .Where(p => p.City == city)
                .OrderBy(p => p.PricePerPerson)
                .ToList();

            ViewBag.City = city;
            return View(packages);
        }

        // Chi tiết gói + form đăng ký
        public IActionResult Details(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var package = _context.TourPackages.FirstOrDefault(p => p.PackageId == id);
            if (package == null) return NotFound();

            var user = _context.Users.FirstOrDefault(u => u.UserId == CurrentUserId);
            ViewBag.ProfileComplete = user?.IsProfileComplete ?? false;
            return View(package);
        }

        // Đăng ký gói -> tạo đơn (chờ thanh toán) -> sang cổng thanh toán
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(int packageId, int numPeople)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var package = _context.TourPackages.FirstOrDefault(p => p.PackageId == packageId);
            if (package == null) return NotFound();

            // BẮT BUỘC hoàn tất hồ sơ trước khi đăng ký
            var user = _context.Users.FirstOrDefault(u => u.UserId == CurrentUserId);
            if (user == null) return RedirectToAction("Login", "Account");
            if (!user.IsProfileComplete)
            {
                TempData["Err"] = "Vui lòng hoàn tất hồ sơ (SĐT, CCCD và 2 ảnh CCCD) trước khi đăng ký tour.";
                return RedirectToAction("Index", "Profile",
                    new { returnUrl = Url.Action("Details", "Tour", new { id = packageId }) });
            }

            if (numPeople < 1) numPeople = 1;

            var booking = new Booking
            {
                UserId = CurrentUserId!.Value,
                PackageId = packageId,
                NumPeople = numPeople,
                TotalAmount = package.PricePerPerson * numPeople,
                Status = BookingStatus.ChoThanhToan,
                CreatedDate = DateTime.Now
            };
            _context.Bookings.Add(booking);
            _context.SaveChanges();

            return RedirectToAction("Payment", new { id = booking.BookingId });
        }

        // Cổng thanh toán (chuyển khoản) - chỉ chủ đơn xem được
        public IActionResult Payment(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var booking = _context.Bookings
                .Include(b => b.Package)
                .FirstOrDefault(b => b.BookingId == id);
            if (booking == null) return NotFound();
            if (booking.UserId != CurrentUserId) return RedirectToAction("History");

            return View(booking);
        }

        // User xác nhận đã chuyển khoản -> chờ admin duyệt
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmPaid(int bookingId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var booking = _context.Bookings.FirstOrDefault(b => b.BookingId == bookingId);
            if (booking == null) return NotFound();
            if (booking.UserId != CurrentUserId) return RedirectToAction("History");

            if (booking.Status == BookingStatus.ChoThanhToan)
            {
                booking.Status = BookingStatus.DaChuyenKhoan;
                _context.SaveChanges();
            }
            TempData["Msg"] = "Đã ghi nhận chuyển khoản. Vui lòng chờ quản trị viên xác nhận.";
            return RedirectToAction("History");
        }

        // Hủy đơn (khi chưa xác nhận)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int bookingId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var booking = _context.Bookings.FirstOrDefault(b => b.BookingId == bookingId);
            if (booking == null) return NotFound();
            if (booking.UserId != CurrentUserId) return RedirectToAction("History");

            if (booking.Status != BookingStatus.DaXacNhan)
            {
                booking.Status = BookingStatus.Huy;
                _context.SaveChanges();
            }
            return RedirectToAction("History");
        }

        // Lịch sử chuyến đi (các đơn đã đăng ký)
        public IActionResult History()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var bookings = _context.Bookings
                .Include(b => b.Package)
                .Where(b => b.UserId == CurrentUserId)
                .OrderByDescending(b => b.CreatedDate)
                .ToList();

            return View(bookings);
        }

        // Chi tiết 1 đơn
        public IActionResult BookingDetails(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var booking = _context.Bookings
                .Include(b => b.Package)
                .FirstOrDefault(b => b.BookingId == id);
            if (booking == null) return NotFound();
            if (booking.UserId != CurrentUserId) return RedirectToAction("History");

            return View(booking);
        }
    }
}