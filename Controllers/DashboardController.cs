using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Data;
using UKK_RIFDAH_B.Filters;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.Models;
using UKK_RIFDAH_B.ViewModels;

namespace UKK_RIFDAH_B.Controllers;

[RoleAuthorize]
public class DashboardController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var completedSales = await db.Sales
            .Include(x => x.Cashier)
            .Where(x => x.Status == "Completed")
            .ToListAsync();

        var latestSales = await db.Sales
            .Include(x => x.Cashier)
            .Where(x => x.Status != "Draft")
            .OrderByDescending(x => x.CreatedAt)
            .Take(5)
            .ToListAsync();

        var saleItems = await db.SaleItems.ToListAsync();
        var recentActivities = await db.ActivityLogs
            .Include(x => x.User)
            .OrderByDescending(x => x.CreatedAt)
            .Take(6)
            .ToListAsync();

        var model = new DashboardViewModel
        {
            ProductCount = await db.Products.CountAsync(),
            CategoryCount = await db.Categories.CountAsync(),
            TransactionCount = completedSales.Count,
            TodayRevenue = completedSales
                .Where(x => x.CreatedAt.Date == today)
                .Sum(x => x.Total),
            PendingDeletionRequests = await db.DeletionRequests.CountAsync(x => x.Status == "Pending"),
            TodayActivityCount = await db.ActivityLogs.CountAsync(x => x.CreatedAt.Date == today),
            LatestSales = latestSales,
            TopProducts = saleItems
                .GroupBy(x => x.ProductName)
                .Select(g => new ProductSalesSummary
                {
                    ProductName = g.Key,
                    Quantity = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Total)
                })
                .OrderByDescending(x => x.Quantity)
                .Take(5)
                .ToList(),
            CashierActivities = completedSales
                .Where(x => x.Cashier != null && x.Cashier.Role == Roles.Petugas)
                .GroupBy(x => x.Cashier!.FullName)
                .Select(g => new CashierActivitySummary
                {
                    CashierName = g.Key,
                    TotalTransactions = g.Count(),
                    Revenue = g.Sum(x => x.Total)
                })
                .OrderByDescending(x => x.TotalTransactions)
                .Take(5)
                .ToList(),
            RecentActivities = recentActivities
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
