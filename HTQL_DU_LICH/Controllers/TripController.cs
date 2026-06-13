using HTQL_DU_LICH.Data;
using HTQL_DU_LICH.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQL_DU_LICH.Controllers
{
    public class TripController : BaseAppController
    {
        public TripController(AppDbContext context) : base(context) { }

        // Trang dashboard chào mừng (giữ nguyên)
        public IActionResult Index()
        {
            return View(_context.Trips.ToList());
        }

        // ===== CÁC CHUYẾN ĐI CỦA TÔI =====
        public IActionResult MyTrips()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var trips = GetMyTrips(CurrentUserId!.Value);
            var tripIds = trips.Select(t => t.TripId).ToList();

            // Đếm số địa điểm & tổng chi phí cho từng chuyến (để hiện trên thẻ)
            ViewBag.PlaceCounts = _context.TripPlaces
                .Where(tp => tripIds.Contains(tp.TripId))
                .GroupBy(tp => tp.TripId)
                .ToDictionary(g => g.Key, g => g.Count());

            ViewBag.ExpenseTotals = _context.Expenses
                .Where(e => tripIds.Contains(e.TripId))
                .GroupBy(e => e.TripId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

            return View(trips);
        }

        // ===== TẠO CHUYẾN ĐI =====
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string tripName, string destination, decimal budget, DateTime startDate, DateTime endDate)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(tripName) || string.IsNullOrWhiteSpace(destination))
            {
                ModelState.AddModelError("", "Vui lòng nhập tên chuyến đi và điểm đến.");
                return View();
            }

            var trip = new Trip
            {
                TripName = tripName,
                Destination = destination,
                Budget = budget,
                StartDate = startDate == default ? DateTime.Now : startDate,
                EndDate = endDate == default ? DateTime.Now.AddDays(1) : endDate,
                LeaderId = CurrentUserId!.Value
            };
            _context.Trips.Add(trip);
            _context.SaveChanges();

            TempData["Msg"] = $"Đã tạo chuyến đi \"{trip.TripName}\". Giờ thêm thành viên để chia chi phí nhé!";
            return RedirectToAction("Details", new { id = trip.TripId });
        }

        // ===== CHI TIẾT + QUẢN LÝ THÀNH VIÊN =====
        public IActionResult Details(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var trip = _context.Trips.FirstOrDefault(t => t.TripId == id);
            if (trip == null) return NotFound();

            var leader = _context.Users.FirstOrDefault(u => u.UserId == trip.LeaderId);
            var members = _context.TripMembers
                .Where(m => m.TripId == id)
                .Include(m => m.User)
                .ToList();

            // Những user có thể thêm (chưa là thành viên và không phải trưởng nhóm)
            var memberIds = members.Select(m => m.UserId).ToList();
            memberIds.Add(trip.LeaderId);
            var available = _context.Users
                .Where(u => !memberIds.Contains(u.UserId))
                .ToList();

            ViewBag.Leader = leader;
            ViewBag.Members = members;
            ViewBag.Available = available;
            ViewBag.PlaceCount = _context.TripPlaces.Count(tp => tp.TripId == id);
            ViewBag.ExpenseTotal = _context.Expenses.Where(e => e.TripId == id).Sum(e => (decimal?)e.Amount) ?? 0;
            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddMember(int tripId, int userId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripId);
            if (trip == null) return NotFound();

            bool already = trip.LeaderId == userId ||
                           _context.TripMembers.Any(m => m.TripId == tripId && m.UserId == userId);
            if (!already)
            {
                _context.TripMembers.Add(new TripMember
                {
                    TripId = tripId,
                    UserId = userId,
                    JoinDate = DateTime.Now,
                    Status = "Accepted"
                });
                _context.SaveChanges();
            }
            return RedirectToAction("Details", new { id = tripId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveMember(int tripMemberId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var m = _context.TripMembers.FirstOrDefault(x => x.TripMemberId == tripMemberId);
            if (m == null) return NotFound();

            int tripId = m.TripId;
            _context.TripMembers.Remove(m);
            _context.SaveChanges();
            return RedirectToAction("Details", new { id = tripId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var trip = _context.Trips.FirstOrDefault(t => t.TripId == id);
            if (trip == null) return NotFound();

            _context.Trips.Remove(trip); // cascade xóa member, chi phí, địa điểm liên kết
            _context.SaveChanges();
            TempData["Msg"] = $"Đã xóa chuyến đi \"{trip.TripName}\".";
            return RedirectToAction("MyTrips");
        }

        // ===== Stub của bạn khác trong nhóm (giữ nguyên) =====
        public IActionResult Live() => View();
        public IActionResult Task() => View();
        public IActionResult Finance() => View();
    }
}
