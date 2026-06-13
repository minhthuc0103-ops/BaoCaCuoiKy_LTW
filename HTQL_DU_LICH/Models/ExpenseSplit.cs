namespace HTQL_DU_LICH.Models
{
    public class ExpenseSplit
    {
        public int ExpenseSplitId { get; set; }

        public int ExpenseId { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }

        public Expense? Expense { get; set; }

        public User? User { get; set; }
    }
}