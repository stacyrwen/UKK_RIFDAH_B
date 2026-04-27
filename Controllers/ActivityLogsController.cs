using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Data;
using UKK_RIFDAH_B.Filters;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.ViewModels;

namespace UKK_RIFDAH_B.Controllers;

[RoleAuthorize(Roles.Admin, Roles.Manager)]
public class ActivityLogsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? selectedRole, string? selectedFeature, int? selectedUserId, DateTime? startDate, DateTime? endDate)
    {
        var query = db.ActivityLogs
            .Include(x => x.User)
            .OrderByDescending(x => x.CreatedAt)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(selectedRole))
        {
            query = query.Where(x => x.User != null && x.User.Role == selectedRole);
        }

        if (!string.IsNullOrWhiteSpace(selectedFeature))
        {
            query = query.Where(x => x.Feature == selectedFeature);
        }

        if (selectedUserId.HasValue)
        {
            query = query.Where(x => x.UserId == selectedUserId.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(x => x.CreatedAt.Date >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            query = query.Where(x => x.CreatedAt.Date <= endDate.Value.Date);
        }

        var model = new ActivityLogIndexViewModel
        {
            SelectedRole = selectedRole,
            SelectedFeature = selectedFeature,
            SelectedUserId = selectedUserId,
            StartDate = startDate,
            EndDate = endDate,
            Users = await db.Users.OrderBy(x => x.FullName).ToListAsync(),
            Logs = await query.Take(200).ToListAsync()
        };

        return View(model);
    }
}
