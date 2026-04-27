namespace UKK_RIFDAH_B.ViewModels;

public class ReportViewModel
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal TotalSales { get; set; }
    public decimal DiscountedSales { get; set; }
    public int Transactions { get; set; }
    public List<ProductSalesSummary> BestSellingProducts { get; set; } = [];
    public List<ProductSalesSummary> LeastSellingProducts { get; set; } = [];
    public List<string> UnsoldProducts { get; set; } = [];
    public List<PeriodSalesSummary> DailySummaries { get; set; } = [];
    public List<PeriodSalesSummary> MonthlySummaries { get; set; } = [];
}
