using HTQL_DU_LICH.Data;
using HTQL_DU_LICH.Models;
using HTQL_DU_LICH.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQL_DU_LICH.Controllers
{
    // AI LẬP LỘ TRÌNH: người dùng đưa điểm đến + ngân sách -> AI vạch tuyến + gợi ý khách sạn
    public class PlannerController : BaseAppController
    {
        private readonly AiPlannerService _ai;

        public PlannerController(AppDbContext context, AiPlannerService ai) : base(context)
        {
            _ai = ai;
        }

        [HttpGet]
        public IActionResult Index(int? tripId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var req = new AiPlanRequest { TripId = tripId };

            // Nếu mở từ một chuyến đi -> điền sẵn điểm đến, ngân sách, số người, địa điểm đã chọn
            if (tripId != null)
            {
                var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripId);
                if (trip != null)
                {
                    req.Destination = trip.Destination;
                    req.Budget = trip.Budget;
                    req.People = GetTripParticipants(trip.TripId).Count;
                    int days = (int)Math.Ceiling((trip.EndDate.Date - trip.StartDate.Date).TotalDays);
                    req.Days = days > 0 ? days : 3;
                    req.ExistingPlaces = _context.TripPlaces
                        .Where(tp => tp.TripId == tripId)
                        .Include(tp => tp.Place)
                        .Select(tp => tp.Place!.Name)
                        .ToList();
                    ViewBag.Trip = trip;
                }
            }

            return View(req);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generate(AiPlanRequest req)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(req.Destination))
            {
                ModelState.AddModelError("", "Vui lòng nhập điểm đến.");
                return View("Index", req);
            }

            // Lấy lại địa điểm đã chọn của chuyến (nếu có) để AI ưu tiên đưa vào
            if (req.TripId != null)
            {
                req.ExistingPlaces = _context.TripPlaces
                    .Where(tp => tp.TripId == req.TripId)
                    .Include(tp => tp.Place)
                    .Select(tp => tp.Place!.Name)
                    .ToList();
                ViewBag.Trip = _context.Trips.FirstOrDefault(t => t.TripId == req.TripId);
            }

            ViewBag.Result = await _ai.GeneratePlanAsync(req);
            return View("Index", req);
        }
    }
}
