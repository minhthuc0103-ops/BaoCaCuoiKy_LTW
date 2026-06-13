namespace HTQL_DU_LICH.Models
{
    public class Debt
    {
        public int DebtId { get; set; }

        public int DebtorId { get; set; }

        public int CreditorId { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; }
    }
}