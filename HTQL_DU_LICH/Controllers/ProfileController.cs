using HTQL_DU_LICH.Data;
using Microsoft.AspNetCore.Mvc;

namespace HTQL_DU_LICH.Controllers
{
    // HỒ SƠ CÁ NHÂN - bắt buộc đủ CCCD + ảnh + SĐT + email trước khi đăng ký tour
    public class ProfileController : BaseAppController
    {
        private readonly IWebHostEnvironment _env;

        public ProfileController(AppDbContext context, IWebHostEnvironment env) : base(context)
        {
            _env = env;
        }

        public IActionResult Index(string? returnUrl)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var user = _context.Users.FirstOrDefault(u => u.UserId == CurrentUserId);
            if (user == null) return RedirectToAction("Login", "Account");

            ViewBag.ReturnUrl = returnUrl;
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(string fullName, string email, string phone,
            string cccd, IFormFile? frontImage, IFormFile? backImage, string? returnUrl)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var user = _context.Users.FirstOrDefault(u => u.UserId == CurrentUserId);
            if (user == null) return RedirectToAction("Login", "Account");

            user.FullName = fullName?.Trim() ?? user.FullName;
            user.Email = email?.Trim() ?? user.Email;
            user.Phone = phone?.Trim();
            user.Cccd = cccd?.Trim();

            var front = await SaveImage(frontImage, "front");
            if (front != null) user.CccdFrontImage = front;

            var back = await SaveImage(backImage, "back");
            if (back != null) user.CccdBackImage = back;

            _context.SaveChanges();

            // cập nhật lại tên hiển thị trên thanh menu
            HttpContext.Session.SetString("UserName", user.FullName);

            if (user.IsProfileComplete && !string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            TempData["Msg"] = user.IsProfileComplete
                ? "Đã lưu hồ sơ. Bạn có thể đăng ký tour ngay bây giờ."
                : "Đã lưu, nhưng hồ sơ chưa đủ (cần SĐT, CCCD và 2 ảnh CCCD).";
            return RedirectToAction("Index");
        }

        // Lưu ảnh upload vào wwwroot/uploads/cccd, trả về đường dẫn web
        private async Task<string?> SaveImage(IFormFile? file, string prefix)
        {
            if (file == null || file.Length == 0) return null;

            var dir = Path.Combine(_env.WebRootPath, "uploads", "cccd");
            Directory.CreateDirectory(dir);

            var ext = Path.GetExtension(file.FileName);
            var name = $"{prefix}_{CurrentUserId}_{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(dir, name);

            using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }
            return "/uploads/cccd/" + name;
        }
    }
}