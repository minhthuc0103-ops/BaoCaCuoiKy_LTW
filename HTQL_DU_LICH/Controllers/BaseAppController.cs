using HTQL_DU_LICH.Data;
using HTQL_DU_LICH.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQL_DU_LICH.Controllers
{
    // Controller cơ sở: chứa các helper dùng chung cho phần của tôi
    // (đăng nhập, phân quyền, lấy chuyến đi & thành viên).
    public abstract class BaseAppController : Controller
    {
        protected readonly AppDbContext _context;

        protected BaseAppController(AppDbContext context)
        {
            _context = context;
        }

        // Id người dùng đang đăng nhập (null nếu chưa đăng nhập)
        protected int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

        protected bool IsLoggedIn => CurrentUserId != null;

        protected bool IsAdmin => HttpContext.Session.GetString("Role") == "Admin";

        // Lấy danh sách chuyến đi mà user tham gia (là trưởng nhóm hoặc thành viên)
        protected List<Trip> GetMyTrips(int userId)
        {
            var memberTripIds = _context.TripMembers
                .Where(m => m.UserId == userId)
                .Select(m => m.TripId);

            return _context.Trips
                .Where(t => t.LeaderId == userId || memberTripIds.Contains(t.TripId))
                .OrderByDescending(t => t.StartDate)
                .ToList();
        }

        // Lấy danh sách thành viên thực tế của chuyến đi = trưởng nhóm + các thành viên.
        // Dùng để chia tiền: 1 người -> đi cá nhân, nhiều người -> đi tua (chia đều).
        protected List<User> GetTripParticipants(int tripId)
        {
            var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripId);
            if (trip == null) return new List<User>();

            var memberUserIds = _context.TripMembers
                .Where(m => m.TripId == tripId)
                .Select(m => m.UserId)
                .ToList();

            // Gộp trưởng nhóm vào, loại trùng
            var allIds = memberUserIds.ToList();
            if (!allIds.Contains(trip.LeaderId))
                allIds.Add(trip.LeaderId);

            return _context.Users
                .Where(u => allIds.Contains(u.UserId))
                .ToList();
        }
    }
}
