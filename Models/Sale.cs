using System.ComponentModel.DataAnnotations;

namespace UKK_RIFDAH_B.Models;

public class Sale
{
    public int Id { get; set; }

    [Required]
    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int CashierId { get; set; }
    public AppUser? Cashier { get; set; }

    [MaxLength(100)]
    public string? CustomerName { get; set; }

    [EmailAddress]
    public string? MemberEmail { get; set; }

    [MaxLength(20)]
    public string? TableNumber { get; set; }

    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal ChangeAmount { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Draft";

    public bool IsPrinted { get; set; }

    [MaxLength(250)]
    public string? Notes { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}
