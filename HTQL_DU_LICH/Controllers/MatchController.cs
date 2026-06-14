using HTQL_DU_LICH.Data;
using HTQL_DU_LICH.Helpers;
using HTQL_DU_LICH.Models;
using HTQL_DU_LICH.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQL_DU_LICH.Controllers
{
    // GHÉP TOUR (Matching) - tìm bạn đồng hành
    public class MatchController : BaseAppController
    {
        public MatchController(AppDbContext context) : base(context) { }

        public IActionResult Index()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            int me = CurrentUserId!.Value;

            var allOpen = _context.TourPosts
                .Include(p => p.Members)
                .Where(p => p.Status == "Open")
                .OrderByDescending(p => p.CreatedDate)
                .ToList();

            // tên người tạo
            var creatorIds = allOpen.Select(p => p.CreatorUserId).Distinct().ToList();
            var names = _context.Users.Where(u => creatorIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.FullName);
            string NameOf(int id) => names.ContainsKey(id) ? names[id] : ("User #" + id);

            // bài của tôi
            var myPosts = allOpen.Where(p => p.CreatorUserId == me)
                .Select(p => new PostMatchVM
                {
                    Post = p,
                    CurrentCount = p.Members?.Count ?? 0,
                    Joined = true,
                    CreatorName = NameOf(p.CreatorUserId)
                }).ToList();
            ViewBag.MyPosts = myPosts;

            // bài để so khớp = bài mở mới nhất của tôi
            var refPost = allOpen.FirstOrDefault(p => p.CreatorUserId == me);

            // gợi ý ghép = bài của người khác
            var suggestions = allOpen
                .Where(p => p.CreatorUserId != me)
                .Select(p => new PostMatchVM
                {
                    Post = p,
                    Score = refPost != null ? TourMatch.Score(refPost, p) : (int?)null,
                    CurrentCount = p.Members?.Count ?? 0,
                    Joined = p.Members?.Any(m => m.UserId == me) ?? false,
                    CreatorName = NameOf(p.CreatorUserId)
                })
                .OrderByDescending(v => v.Score ?? -1)
                .ThenByDescending(v => v.Post.CreatedDate)
                .ToList();

            ViewBag.HasRef = refPost != null;
            return View(suggestions);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            ViewBag.Interests = TourMatch.AllInterests;
            return View(new TourPost());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TourPost model, string[] interests)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            model.Interests = interests != null ? string.Join(",", interests) : null;

            if (!ModelState.IsValid)
            {
                ViewBag.Interests = TourMatch.AllInterests;
                return View(model);
            }

            model.CreatorUserId = CurrentUserId!.Value;
            model.Status = "Open";
            model.CreatedDate = DateTime.Now;
            _context.TourPosts.Add(model);
            _context.SaveChanges();

            // người tạo là thành viên đầu tiên
            _context.TourPostMembers.Add(new TourPostMember
            {
                PostId = model.PostId,
                UserId = model.CreatorUserId,
                JoinedDate = DateTime.Now
            });
            _context.SaveChanges();

            TempData["Msg"] = "Đã đăng bài ghép tour!";
            return RedirectToAction("Details", new { id = model.PostId });
        }

        public IActionResult Details(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            int me = CurrentUserId!.Value;

            var post = _context.TourPosts
                .Include(p => p.Members)
                .FirstOrDefault(p => p.PostId == id);
            if (post == null) return NotFound();

            var memberIds = post.Members?.Select(m => m.UserId).ToList() ?? new List<int>();
            ViewBag.MemberNames = _context.Users.Where(u => memberIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.FullName);
            ViewBag.CreatorName = _context.Users.Where(u => u.UserId == post.CreatorUserId)
                .Select(u => u.FullName).FirstOrDefault() ?? "—";

            ViewBag.CurrentCount = post.Members?.Count ?? 0;
            ViewBag.IsCreator = post.CreatorUserId == me;
            ViewBag.Joined = post.Members?.Any(m => m.UserId == me) ?? false;
            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Join(int postId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            int me = CurrentUserId!.Value;

            var post = _context.TourPosts.Include(p => p.Members).FirstOrDefault(p => p.PostId == postId);
            if (post == null) return NotFound();

            int count = post.Members?.Count ?? 0;
            bool already = post.Members?.Any(m => m.UserId == me) ?? false;

            if (post.Status != "Open")
                TempData["Err"] = "Bài đăng này đã đóng.";
            else if (already)
                TempData["Err"] = "Bạn đã tham gia bài này rồi.";
            else if (count >= post.NumPeopleNeeded)
                TempData["Err"] = "Bài đăng đã đủ người.";
            else
            {
                _context.TourPostMembers.Add(new TourPostMember { PostId = postId, UserId = me, JoinedDate = DateTime.Now });
                // đủ người thì tự đóng
                if (count + 1 >= post.NumPeopleNeeded) post.Status = "Closed";
                _context.SaveChanges();
                TempData["Msg"] = "Tham gia thành công!";
            }
            return RedirectToAction("Details", new { id = postId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Leave(int postId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            int me = CurrentUserId!.Value;

            var post = _context.TourPosts.FirstOrDefault(p => p.PostId == postId);
            if (post == null) return NotFound();
            if (post.CreatorUserId == me)
            {
                TempData["Err"] = "Trưởng đoàn không thể rời bài. Hãy đóng bài nếu muốn hủy.";
                return RedirectToAction("Details", new { id = postId });
            }

            var mem = _context.TourPostMembers.FirstOrDefault(m => m.PostId == postId && m.UserId == me);
            if (mem != null)
            {
                _context.TourPostMembers.Remove(mem);
                if (post.Status == "Closed") post.Status = "Open"; // mở lại vì thiếu người
                _context.SaveChanges();
            }
            return RedirectToAction("Details", new { id = postId });
        }

        // Trưởng đoàn kick thành viên
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Kick(int postId, int userId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            int me = CurrentUserId!.Value;

            var post = _context.TourPosts.FirstOrDefault(p => p.PostId == postId);
            if (post == null) return NotFound();
            if (post.CreatorUserId != me) return RedirectToAction("Details", new { id = postId });
            if (userId == post.CreatorUserId) return RedirectToAction("Details", new { id = postId });

            var mem = _context.TourPostMembers.FirstOrDefault(m => m.PostId == postId && m.UserId == userId);
            if (mem != null)
            {
                _context.TourPostMembers.Remove(mem);
                if (post.Status == "Closed") post.Status = "Open";
                _context.SaveChanges();
            }
            return RedirectToAction("Details", new { id = postId });
        }

        // Trưởng đoàn đóng / mở lại bài
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleClose(int postId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            int me = CurrentUserId!.Value;

            var post = _context.TourPosts.FirstOrDefault(p => p.PostId == postId);
            if (post == null) return NotFound();
            if (post.CreatorUserId != me) return RedirectToAction("Details", new { id = postId });

            post.Status = post.Status == "Open" ? "Closed" : "Open";
            _context.SaveChanges();
            return RedirectToAction("Details", new { id = postId });
        }
    }
}