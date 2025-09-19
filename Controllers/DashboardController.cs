using Microsoft.AspNetCore.Mvc;
using Mt5Dashboard.Models;
using Mt5Dashboard.Services;

namespace Mt5Dashboard.Controllers;

public class DashboardController : Controller
{
    private readonly IMt5Service mt5Service;

    public DashboardController(IMt5Service mt5)
    {
        mt5Service = mt5;
    }

    public async Task<IActionResult> Index(string accountId = "12345")
    {
        try
        {
            var account = await mt5Service.GetAccountDetailsAsync(accountId);
            if (account == null)
            {
                ViewBag.Error = "Account data not found.";
                return View();
            }

            var trades = await mt5Service.GetOpenTradesAsync(accountId);

            var result = new DashboardViewModel
            {
                Account = account,
                OpenTradesCount = trades.Count
            };

            return View(result);
        }
        catch (Exception)
        {

            throw;
        }
    }
}
