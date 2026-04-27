using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Data;
using UKK_RIFDAH_B.Filters;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.ViewModels;

namespace UKK_RIFDAH_B.Controllers;

[RoleAuthorize(Roles.Admin, Roles.Manager)]
public class ReportsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
    {
        var query = db.Sales.Include(x => x.Items).Where(x => x.Status == "Completed").AsQueryable();

        if (startDate.HasValue)
        {
            query = query.Where(x => x.CreatedAt.Date >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            query = query.Where(x => x.CreatedAt.Date <= endDate.Value.Date);
        }

        var sales = await query.ToListAsync();
        var saleItems = sales.SelectMany(x => x.Items).ToList();
        var soldProductNames = saleItems.Select(x => x.ProductName).Distinct().ToHashSet();
        var allProductNames = await db.Products.Select(x => x.Name).ToListAsync();

        var model = new ReportViewModel
        {
            StartDate = startDate,
            EndDate = endDate,
            Transactions = sales.Count,
            TotalSales = sales.Sum(x => x.Total),
            DiscountedSales = sales.Where(x => x.DiscountAmount > 0).Sum(x => x.Total),
            BestSellingProducts = saleItems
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
            LeastSellingProducts = saleItems
                .GroupBy(x => x.ProductName)
                .Select(g => new ProductSalesSummary
                {
                    ProductName = g.Key,
                    Quantity = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Total)
                })
                .OrderBy(x => x.Quantity)
                .Take(5)
                .ToList(),
            UnsoldProducts = allProductNames.Where(x => !soldProductNames.Contains(x)).ToList(),
            DailySummaries = sales
                .GroupBy(x => x.CreatedAt.Date)
                .Select(g => new PeriodSalesSummary
                {
                    Label = g.Key.ToString("dd/MM/yyyy"),
                    Transactions = g.Count(),
                    Revenue = g.Sum(x => x.Total)
                })
                .OrderByDescending(x => DateTime.ParseExact(x.Label, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture))
                .Take(7)
                .ToList(),
            MonthlySummaries = sales
                .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
                .Select(g => new PeriodSalesSummary
                {
                    Label = $"{g.Key.Month:D2}/{g.Key.Year}",
                    Transactions = g.Count(),
                    Revenue = g.Sum(x => x.Total)
                })
                .OrderByDescending(x => x.Label)
                .Take(6)
                .ToList()
        };

        return View(model);
    }
}
