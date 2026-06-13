using HTQL_DU_LICH.Data;
using HTQL_DU_LICH.Models;
using HTQL_DU_LICH.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HTQL_DU_LICH.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // --- ĐĂNG NHẬP ---
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(LoginVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == model.Password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", user.FullName);
                HttpContext.Session.SetString("Role", user.Role ?? "User");

                // Phân quyền: admin vào trang quản trị, user vào trang chính
                if ((user.Role ?? "User") == "Admin")
                    return RedirectToAction("Index", "Admin");
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Email hoặc mật khẩu không chính xác!");
            return View(model);
        }

        // --- ĐĂNG KÝ ---
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(RegisterVM model)
        {
            // Kiểm tra validate chung
            if (!ModelState.IsValid) return View(model);

            // Kiểm tra mật khẩu khớp
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Mật khẩu nhập lại không khớp!");
                return View(model);
            }

            // Kiểm tra Email đã tồn tại
            if (_context.Users.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("", "Email này đã được đăng ký!");
                return View(model);
            }

            // Chỉ chấp nhận 2 vai trò hợp lệ
            var role = (model.Role == "Admin") ? "Admin" : "User";

            // Tạo người dùng mới
            var newUser = new User
            {
                Email = model.Email,
                FullName = model.FullName,
                PasswordHash = model.Password,
                Role = role
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            // Gửi thông báo thành công sang trang Login
            TempData["SuccessMessage"] = "Đăng ký thành công! Hãy đăng nhập.";
            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}