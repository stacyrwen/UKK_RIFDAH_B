using UKK_RIFDAH_B.Models;

namespace UKK_RIFDAH_B.ViewModels;

public class ActivityLogIndexViewModel
{
    public string? SelectedRole { get; set; }
    public string? SelectedFeature { get; set; }
    public int? SelectedUserId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<AppUser> Users { get; set; } = [];
    public List<ActivityLog> Logs { get; set; } = [];
}
