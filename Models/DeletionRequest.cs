using System.ComponentModel.DataAnnotations;

namespace UKK_RIFDAH_B.Models;

public class DeletionRequest
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public Sale? Sale { get; set; }
    public int RequestedById { get; set; }
    public AppUser? RequestedBy { get; set; }

    [Required, MaxLength(200)]
    public string Reason { get; set; } = string.Empty;

    public DateTime RequestedAt { get; set; } = DateTime.Now;

    [MaxLength(20)]
    public string Status { get; set; } = "Pending";
}
