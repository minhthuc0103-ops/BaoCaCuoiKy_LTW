using HTQL_DU_LICH.Models;

namespace HTQL_DU_LICH.ViewModels
{
    // Một dòng thể hiện số dư của 1 thành viên
    public class MemberBalanceVM
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public decimal Paid { get; set; }   // Đã chi
        public decimal Share { get; set; }  // Phải gánh
        public decimal Balance => Paid - Share; // >0: được nhận lại, <0: phải trả thêm
    }

    // Một gợi ý tất toán: ai trả ai bao nhiêu
    public class SettlementVM
    {
        public string FromName { get; set; } = string.Empty;
        public string ToName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    // Dòng tổng quan chi phí mỗi chuyến (cho màn admin)
    public class AdminExpenseRowVM
    {
        public Trip Trip { get; set; } = null!;
        public decimal Total { get; set; }
        public int Count { get; set; }
    }

    public class ExpenseDashboardVM
    {
        public Trip Trip { get; set; } = null!;
        public bool IsSolo { get; set; }           // true: đi cá nhân -> phiếu riêng
        public int MemberCount { get; set; }
        public decimal TotalSpent { get; set; }
        public List<Expense> Expenses { get; set; } = new();
        public List<MemberBalanceVM> Balances { get; set; } = new();
        public List<SettlementVM> Settlements { get; set; } = new();

        // Map UserId -> tên để hiển thị "Người trả"
        public Dictionary<int, string> UserNames { get; set; } = new();
    }
}
