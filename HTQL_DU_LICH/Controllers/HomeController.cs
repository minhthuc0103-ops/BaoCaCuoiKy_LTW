using HTQL_DU_LICH.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics; // Dùng cho Activity
using Microsoft.AspNetCore.Http;

namespace HTQL_DU_LICH.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Kiểm tra Session
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            // Admin không dùng trang chính của user -> đưa về trang quản trị
            if (HttpContext.Session.GetString("Role") == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // CÁCH SỬA: Sử dụng tên đầy đủ System.Diagnostics.Activity để tránh xung đột
            return View(new ErrorViewModel
            {
                RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}