using UKK_RIFDAH_B.Models;

namespace UKK_RIFDAH_B.ViewModels;

public class SalesHistoryViewModel
{
    public string? CashierName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<Sale> Sales { get; set; } = [];
    public List<string> CashierOptions { get; set; } = [];
}
