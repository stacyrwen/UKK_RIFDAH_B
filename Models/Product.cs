using System.ComponentModel.DataAnnotations;

namespace UKK_RIFDAH_B.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Barcode { get; set; } = string.Empty;

    [Range(0, 999999999)]
    public decimal Price { get; set; }

    [Range(0, 999999)]
    public int Stock { get; set; }

    [Range(0, 100)]
    public decimal DiscountPercent { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime? ExpiredAt { get; set; }

    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
