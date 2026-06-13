namespace HTQL_DU_LICH.Models
{
    public class Expense
    {
        public int ExpenseId { get; set; }

        public int TripId { get; set; }

        public int PaidBy { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; }

        public DateTime ExpenseDate { get; set; }

        public Trip? Trip { get; set; }

        public ICollection<ExpenseSplit>? ExpenseSplits { get; set; }
    }
}