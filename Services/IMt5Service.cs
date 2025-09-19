using Mt5Dashboard.Models;

namespace Mt5Dashboard.Services
{
    public interface IMt5Service
    {
        Task<AccountDetails?> GetAccountDetailsAsync(string accountId);
        Task<List<Trade>> GetOpenTradesAsync(string accountId);
    }
}
