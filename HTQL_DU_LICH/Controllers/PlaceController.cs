using HTQL_DU_LICH.Data;
using HTQL_DU_LICH.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQL_DU_LICH.Controllers
{
    // QUẢN LÝ ĐỊA ĐIỂM THAM QUAN (giao diện User)
    // Duyệt kho địa điểm chung -> thêm vào chuyến đi của mình.
    public class PlaceController : BaseAppController
    {
        public PlaceController(AppDbContext context) : base(context) { }

        // Duyệt kho địa điểm, có tìm kiếm + lọc theo loại hình
        public IActionResult Index(string? keyword, string? category)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var query = _context.Places.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p => p.Name.Contains(keyword) || p.City.Contains(keyword));

            if (!string.IsNullOrWhiteSpace(category) && category != "Tất cả")
                query = query.Where(p => p.Category == category);

            ViewBag.Keyword = keyword;
            ViewBag.Category = category ?? "Tất cả";
            ViewBag.Categories = _context.Places.Select(p => p.Category).Distinct().ToList();

            return View(query.OrderBy(p => p.City).ThenBy(p => p.Name).ToList());
        }

        // Chi tiết 1 địa điểm + dropdown chọn chuyến đi để thêm vào
        public IActionResult Details(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var place = _context.Places.FirstOrDefault(p => p.PlaceId == id);
            if (place == null) return NotFound();

            ViewBag.MyTrips = GetMyTrips(CurrentUserId!.Value);
            return View(place);
        }

        // Thêm địa điểm vào chuyến đi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToTrip(int placeId, int tripId, string? note)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var place = _context.Places.FirstOrDefault(p => p.PlaceId == placeId);
            var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripId);
            if (place == null || trip == null) return NotFound();

            // RÀNG BUỘC THEO MIỀN: 1 chuyến chỉ đi trong cùng 1 miền.
            // Neo theo MIỀN CỦA ĐIỂM ĐẾN + miền của các địa điểm đã thêm.
            var newRegion = HTQL_DU_LICH.Helpers.VietnamRegion.Of(place.City);

            var anchorRegions = _context.TripPlaces
                .Where(tp => tp.TripId == tripId)
                .Select(tp => tp.Place!.City)
                .ToList()
                .Select(HTQL_DU_LICH.Helpers.VietnamRegion.Of)
                .ToList();
            anchorRegions.Add(HTQL_DU_LICH.Helpers.VietnamRegion.Of(trip.Destination));

            var knownAnchors = anchorRegions.Where(r => r != "Khác").Distinct().ToList();

            if (newRegion != "Khác" && knownAnchors.Any() && !knownAnchors.Contains(newRegion))
            {
                TempData["Err"] = $"Không thể thêm \"{place.Name}\" ({place.City} – {newRegion}). " +
                    $"Chuyến \"{trip.TripName}\" thuộc {string.Join(", ", knownAnchors)} — " +
                    $"một chuyến chỉ nên gói gọn trong cùng một miền.";
                return RedirectToAction("MyTrip", new { tripId });
            }

            // Tránh thêm trùng cùng 1 địa điểm vào 1 chuyến
            bool exists = _context.TripPlaces.Any(tp => tp.TripId == tripId && tp.PlaceId == placeId);
            if (!exists)
            {
                int nextOrder = _context.TripPlaces.Count(tp => tp.TripId == tripId) + 1;
                _context.TripPlaces.Add(new TripPlace
                {
                    TripId = tripId,
                    PlaceId = placeId,
                    AddedByUserId = CurrentUserId!.Value,
                    Note = note,
                    VisitOrder = nextOrder
                });
                _context.SaveChanges();
                TempData["Msg"] = $"Đã thêm \"{place.Name}\" vào chuyến \"{trip.TripName}\".";
            }
            else
            {
                TempData["Msg"] = $"Địa điểm \"{place.Name}\" đã có trong chuyến này rồi.";
            }

            return RedirectToAction("MyTrip", new { tripId });
        }

        // Xem các địa điểm đã thêm vào 1 chuyến đi.
        // Không truyền tripId -> hiện danh sách chuyến để chọn.
        public IActionResult MyTrip(int? tripId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var myTrips = GetMyTrips(CurrentUserId!.Value);
            ViewBag.MyTrips = myTrips;

            if (tripId == null)
                return View("MyTripSelect");

            var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripId);
            if (trip == null) return NotFound();

            var tripPlaces = _context.TripPlaces
                .Where(tp => tp.TripId == tripId)
                .Include(tp => tp.Place)
                .OrderBy(tp => tp.VisitOrder)
                .ToList();

            ViewBag.Trip = trip;
            return View(tripPlaces);
        }

        // Bỏ địa điểm khỏi chuyến đi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromTrip(int tripPlaceId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var tp = _context.TripPlaces.FirstOrDefault(x => x.TripPlaceId == tripPlaceId);
            if (tp == null) return NotFound();

            int tripId = tp.TripId;
            _context.TripPlaces.Remove(tp);
            _context.SaveChanges();

            return RedirectToAction("MyTrip", new { tripId });
        }
    }
}
