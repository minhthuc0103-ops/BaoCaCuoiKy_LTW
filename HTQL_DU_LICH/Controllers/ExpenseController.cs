using HTQL_DU_LICH.Data;
using HTQL_DU_LICH.Models;
using HTQL_DU_LICH.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQL_DU_LICH.Controllers
{
    // QUẢN LÝ CHI PHÍ CHUNG (giao diện User) - làm theo từng chuyến đi
    public class ExpenseController : BaseAppController
    {
        public ExpenseController(AppDbContext context) : base(context) { }

        // Trang dashboard chi phí của 1 chuyến đi.
        // Nếu chưa chọn chuyến -> hiện danh sách chuyến để chọn.
        public IActionResult Index(int? tripId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var myTrips = GetMyTrips(CurrentUserId!.Value);

            // Chưa chọn chuyến -> cho chọn
            if (tripId == null)
            {
                ViewBag.MyTrips = myTrips;
                return View("SelectTrip");
            }

            var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripId);
            if (trip == null) return NotFound();

            var participants = GetTripParticipants(trip.TripId);
            var memberCount = participants.Count;
            bool isSolo = memberCount <= 1;

            var expenses = _context.Expenses
                .Where(e => e.TripId == trip.TripId)
                .Include(e => e.ExpenseSplits)
                .OrderByDescending(e => e.ExpenseDate)
                .ToList();

            // Bảng tên user (gồm cả người trả có thể không nằm trong participants)
            var allUserIds = participants.Select(p => p.UserId)
                .Union(expenses.Select(e => e.PaidBy))
                .Distinct().ToList();
            var userNames = _context.Users
                .Where(u => allUserIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.FullName);

            var vm = new ExpenseDashboardVM
            {
                Trip = trip,
                IsSolo = isSolo,
                MemberCount = memberCount,
                TotalSpent = expenses.Sum(e => e.Amount),
                Expenses = expenses,
                UserNames = userNames
            };

            if (isSolo)
            {
                // Đi cá nhân: chỉ là phiếu chi riêng, không cần chia hay tất toán.
                ViewBag.MyTrips = myTrips;
                return View(vm);
            }

            // Đi tua: tính số dư từng người + gợi ý tất toán.
            var balances = participants.Select(p => new MemberBalanceVM
            {
                UserId = p.UserId,
                FullName = p.FullName,
                Paid = expenses.Where(e => e.PaidBy == p.UserId).Sum(e => e.Amount),
                Share = expenses
                    .SelectMany(e => e.ExpenseSplits ?? new List<ExpenseSplit>())
                    .Where(s => s.UserId == p.UserId)
                    .Sum(s => s.Amount)
            }).ToList();

            vm.Balances = balances;
            vm.Settlements = BuildSettlements(balances);

            ViewBag.MyTrips = myTrips;
            return View(vm);
        }

        // Form thêm khoản chi
        [HttpGet]
        public IActionResult Create(int tripId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripId);
            if (trip == null) return NotFound();

            ViewBag.Trip = trip;
            ViewBag.Participants = GetTripParticipants(tripId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int tripId, int paidBy, decimal amount, string description, DateTime? expenseDate)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripId);
            if (trip == null) return NotFound();

            if (amount <= 0)
            {
                ModelState.AddModelError("", "Số tiền phải lớn hơn 0.");
                ViewBag.Trip = trip;
                ViewBag.Participants = GetTripParticipants(tripId);
                return View();
            }

            var expense = new Expense
            {
                TripId = tripId,
                PaidBy = paidBy,
                Amount = amount,
                Description = string.IsNullOrWhiteSpace(description) ? "Khoản chi" : description,
                ExpenseDate = expenseDate ?? DateTime.Now
            };
            _context.Expenses.Add(expense);
            _context.SaveChanges();

            // Chia tiền theo số thành viên
            var participants = GetTripParticipants(tripId);
            if (participants.Count > 1)
            {
                // Đi tua -> chia đều, phần lẻ dồn cho người cuối (tránh lệch khi làm tròn).
                int n = participants.Count;
                decimal baseShare = Math.Round(amount / n, 0, MidpointRounding.AwayFromZero);
                decimal accumulated = 0;

                for (int i = 0; i < n; i++)
                {
                    decimal share = (i == n - 1) ? (amount - accumulated) : baseShare;
                    accumulated += baseShare;

                    _context.ExpenseSplits.Add(new ExpenseSplit
                    {
                        ExpenseId = expense.ExpenseId,
                        UserId = participants[i].UserId,
                        Amount = share
                    });
                }
            }
            else if (participants.Count == 1)
            {
                // Đi cá nhân -> 1 phiếu cho chính người đó
                _context.ExpenseSplits.Add(new ExpenseSplit
                {
                    ExpenseId = expense.ExpenseId,
                    UserId = participants[0].UserId,
                    Amount = amount
                });
            }
            _context.SaveChanges();

            return RedirectToAction("Index", new { tripId });
        }

        // Xóa khoản chi (split tự xóa theo cascade)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int expenseId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var expense = _context.Expenses.FirstOrDefault(e => e.ExpenseId == expenseId);
            if (expense == null) return NotFound();

            int tripId = expense.TripId;
            _context.Expenses.Remove(expense);
            _context.SaveChanges();

            return RedirectToAction("Index", new { tripId });
        }

        // Thuật toán tất toán tối giản: ghép người dư tiền với người thiếu tiền.
        private List<SettlementVM> BuildSettlements(List<MemberBalanceVM> balances)
        {
            var result = new List<SettlementVM>();

            // Bản sao để chỉnh sửa
            var creditors = balances.Where(b => b.Balance > 0)
                .Select(b => new { b.FullName, Amount = b.Balance }).ToList()
                .Select(x => new MutableBal { Name = x.FullName, Amount = x.Amount }).ToList();
            var debtors = balances.Where(b => b.Balance < 0)
                .Select(b => new MutableBal { Name = b.FullName, Amount = -b.Balance }).ToList();

            int i = 0, j = 0;
            while (i < debtors.Count && j < creditors.Count)
            {
                var pay = Math.Min(debtors[i].Amount, creditors[j].Amount);
                if (pay > 0)
                {
                    result.Add(new SettlementVM
                    {
                        FromName = debtors[i].Name,
                        ToName = creditors[j].Name,
                        Amount = pay
                    });
                }
                debtors[i].Amount -= pay;
                creditors[j].Amount -= pay;

                if (debtors[i].Amount <= 0) i++;
                if (creditors[j].Amount <= 0) j++;
            }

            return result;
        }

        private class MutableBal
        {
            public string Name { get; set; } = string.Empty;
            public decimal Amount { get; set; }
        }
    }
}
