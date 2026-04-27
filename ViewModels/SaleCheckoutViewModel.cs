using UKK_RIFDAH_B.Models;

namespace UKK_RIFDAH_B.ViewModels;

public class SaleCheckoutViewModel
{
    public Sale Sale { get; set; } = new();
    public List<Product> ProductOptions { get; set; } = [];
    public string? Barcode { get; set; }
}
