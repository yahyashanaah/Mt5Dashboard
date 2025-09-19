using System.Text.Json;
using Mt5Dashboard.Models;

namespace Mt5Dashboard.Services;

public class Mt5Service : IMt5Service
{
    private readonly IWebHostEnvironment _env;

    public Mt5Service(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<AccountDetails?> GetAccountDetailsAsync(string accountId)
    {
        var path = Path.Combine(_env.WebRootPath, "mock", "accountDetails.json");
        if (!File.Exists(path)) return null;
        var json = await File.ReadAllTextAsync(path);
        var details = JsonSerializer.Deserialize<AccountDetails>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return details;
    }

    public async Task<List<Trade>> GetOpenTradesAsync(string accountId)
    {
        var path = Path.Combine(_env.WebRootPath, "mock", "openTrades.json");
        if (!File.Exists(path)) return new List<Trade>();
        var json = await File.ReadAllTextAsync(path);
        var trades = JsonSerializer.Deserialize<List<Trade>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return trades ?? new List<Trade>();
    }
}
