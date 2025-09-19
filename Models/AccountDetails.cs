namespace Mt5Dashboard.Models
{
    public class AccountDetails
    {
        public string AccountId { get; set; }
        public double Balance { get; set; }
        public double Equity { get; set; }
        public double MarginLevel { get; set; }
        public DateTime LastLogin { get; set; }
        public string Status { get; set; }
    }
}
