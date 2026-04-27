using UKK_RIFDAH_B.Models;

namespace UKK_RIFDAH_B.ViewModels;

public class DashboardViewModel
{
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int TransactionCount { get; set; }
    public decimal TodayRevenue { get; set; }
    public int PendingDeletionRequests { get; set; }
    public int TodayActivityCount { get; set; }
    public List<Sale> LatestSales { get; set; } = [];
    public List<ProductSalesSummary> TopProducts { get; set; } = [];
    public List<CashierActivitySummary> CashierActivities { get; set; } = [];
    public List<ActivityLog> RecentActivities { get; set; } = [];
}
