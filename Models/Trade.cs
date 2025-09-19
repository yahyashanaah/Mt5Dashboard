namespace Mt5Dashboard.Models
{
    public class Trade
    {
        public string Ticket { get; set; }
        public string Symbol { get; set; }
        public double Volume { get; set; }
        public double Profit { get; set; }
    }
}
