using HTQL_DU_LICH.Data;
using HTQL_DU_LICH.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQL_DU_LICH.Controllers
{
    // GIAO DIỆN ADMIN cho 2 phần: kho địa điểm tham quan + tổng quan chi phí
    public class AdminController : BaseAppController
    {
        public AdminController(AppDbContext context) : base(context) { }

        // Chặn toàn bộ AdminController nếu không phải Admin
        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            if (!IsLoggedIn)
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }
            if (!IsAdmin)
            {
                context.Result = RedirectToAction("Index", "Home");
                return;
            }
            base.OnActionExecuting(context);
        }

        // Bảng điều khiển admin
        public IActionResult Index()
        {
            ViewBag.PackageCount = _context.TourPackages.Count();
            ViewBag.BookingCount = _context.Bookings.Count();
            ViewBag.PendingCount = _context.Bookings.Count(b => b.Status == HTQL_DU_LICH.Models.BookingStatus.DaChuyenKhoan);
            ViewBag.Revenue = _context.Bookings
                .Where(b => b.Status == HTQL_DU_LICH.Models.BookingStatus.DaXacNhan)
                .Sum(b => (decimal?)b.TotalAmount) ?? 0;
            ViewBag.UserCount = _context.Users.Count();
            return View();
        }

        // ============ QUẢN LÝ KHO ĐỊA ĐIỂM ============

        public IActionResult Places(string? keyword)
        {
            var query = _context.Places.AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p => p.Name.Contains(keyword) || p.City.Contains(keyword));

            ViewBag.Keyword = keyword;
            return View(query.OrderByDescending(p => p.PlaceId).ToList());
        }

        [HttpGet]
        public IActionResult CreatePlace() => View("PlaceForm", new Place());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreatePlace(Place model)
        {
            if (!ModelState.IsValid) return View("PlaceForm", model);

            model.CreatedDate = DateTime.Now;
            _context.Places.Add(model);
            _context.SaveChanges();
            TempData["Msg"] = $"Đã thêm địa điểm \"{model.Name}\".";
            return RedirectToAction("Places");
        }

        [HttpGet]
        public IActionResult EditPlace(int id)
        {
            var place = _context.Places.FirstOrDefault(p => p.PlaceId == id);
            if (place == null) return NotFound();
            return View("PlaceForm", place);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPlace(Place model)
        {
            if (!ModelState.IsValid) return View("PlaceForm", model);

            var place = _context.Places.FirstOrDefault(p => p.PlaceId == model.PlaceId);
            if (place == null) return NotFound();

            place.Name = model.Name;
            place.City = model.City;
            place.Address = model.Address;
            place.Category = model.Category;
            place.Description = model.Description;
            place.ImageUrl = model.ImageUrl;
            place.EstimatedPrice = model.EstimatedPrice;
            _context.SaveChanges();

            TempData["Msg"] = $"Đã cập nhật địa điểm \"{place.Name}\".";
            return RedirectToAction("Places");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePlace(int id)
        {
            var place = _context.Places.FirstOrDefault(p => p.PlaceId == id);
            if (place == null) return NotFound();

            _context.Places.Remove(place);
            _context.SaveChanges();
            TempData["Msg"] = $"Đã xóa địa điểm \"{place.Name}\".";
            return RedirectToAction("Places");
        }

        // ============ TỔNG QUAN CHI PHÍ ============

        public IActionResult Expenses()
        {
            var trips = _context.Trips.ToList();
            var expenses = _context.Expenses.ToList();

            // Gom chi phí theo từng chuyến đi
            var rows = trips.Select(t => new HTQL_DU_LICH.ViewModels.AdminExpenseRowVM
            {
                Trip = t,
                Total = expenses.Where(e => e.TripId == t.TripId).Sum(e => e.Amount),
                Count = expenses.Count(e => e.TripId == t.TripId)
            })
            .OrderByDescending(x => x.Total)
            .ToList();

            ViewBag.GrandTotal = expenses.Sum(e => e.Amount);
            ViewBag.Rows = rows;
            return View();
        }

        // ============ QUẢN LÝ GÓI TOUR ============

        public IActionResult Packages(string? keyword)
        {
            var query = _context.TourPackages.AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p => p.Name.Contains(keyword) || p.City.Contains(keyword));

            ViewBag.Keyword = keyword;
            return View(query.OrderBy(p => p.City).ThenBy(p => p.PricePerPerson).ToList());
        }

        [HttpGet]
        public IActionResult CreatePackage() => View("PackageForm", new TourPackage());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreatePackage(TourPackage model)
        {
            if (!ModelState.IsValid) return View("PackageForm", model);
            model.CreatedDate = DateTime.Now;
            _context.TourPackages.Add(model);
            _context.SaveChanges();
            TempData["Msg"] = $"Đã thêm gói \"{model.Name}\".";
            return RedirectToAction("Packages");
        }

        [HttpGet]
        public IActionResult EditPackage(int id)
        {
            var p = _context.TourPackages.FirstOrDefault(x => x.PackageId == id);
            if (p == null) return NotFound();
            return View("PackageForm", p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPackage(TourPackage model)
        {
            if (!ModelState.IsValid) return View("PackageForm", model);
            var p = _context.TourPackages.FirstOrDefault(x => x.PackageId == model.PackageId);
            if (p == null) return NotFound();

            p.City = model.City;
            p.Name = model.Name;
            p.PricePerPerson = model.PricePerPerson;
            p.DurationText = model.DurationText;
            p.Hotel = model.Hotel;
            p.IncludedPlaces = model.IncludedPlaces;
            p.Description = model.Description;
            p.ImageUrl = model.ImageUrl;
            _context.SaveChanges();
            TempData["Msg"] = $"Đã cập nhật gói \"{p.Name}\".";
            return RedirectToAction("Packages");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePackage(int id)
        {
            var p = _context.TourPackages.FirstOrDefault(x => x.PackageId == id);
            if (p == null) return NotFound();
            _context.TourPackages.Remove(p);
            _context.SaveChanges();
            TempData["Msg"] = $"Đã xóa gói \"{p.Name}\".";
            return RedirectToAction("Packages");
        }

        // ============ DUYỆT ĐƠN ĐĂNG KÝ ============

        public IActionResult Bookings()
        {
            var bookings = _context.Bookings
                .Include(b => b.Package)
                .OrderByDescending(b => b.CreatedDate)
                .ToList();

            // Bảng tên user
            var userIds = bookings.Select(b => b.UserId).Distinct().ToList();
            ViewBag.UserNames = _context.Users
                .Where(u => userIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.FullName);

            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmBooking(int bookingId)
        {
            var b = _context.Bookings.FirstOrDefault(x => x.BookingId == bookingId);
            if (b == null) return NotFound();
            b.Status = HTQL_DU_LICH.Models.BookingStatus.DaXacNhan;
            _context.SaveChanges();
            TempData["Msg"] = "Đã xác nhận thanh toán cho đơn #" + bookingId + ".";
            return RedirectToAction("Bookings");
        }
    }
}
