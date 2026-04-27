using UKK_RIFDAH_B.Data;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.Models;

namespace UKK_RIFDAH_B.Services;

public class ActivityLogger(AppDbContext db, IHttpContextAccessor httpContextAccessor)
{
    public async Task LogAsync(string action, string feature, string? description = null, string? referenceNumber = null)
    {
        var userId = httpContextAccessor.HttpContext?.Session.GetInt32(SessionKeys.UserId);

        db.ActivityLogs.Add(new ActivityLog
        {
            UserId = userId,
            Action = action,
            Feature = feature,
            Description = description,
            ReferenceNumber = referenceNumber
        });

        await db.SaveChangesAsync();
    }
}
