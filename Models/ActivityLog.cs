using System.ComponentModel.DataAnnotations;

namespace UKK_RIFDAH_B.Models;

public class ActivityLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public AppUser? User { get; set; }

    [Required, MaxLength(100)]
    public string Action { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Feature { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }

    [MaxLength(50)]
    public string? ReferenceNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
