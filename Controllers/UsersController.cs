using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Data;
using UKK_RIFDAH_B.Filters;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.Models;
using UKK_RIFDAH_B.Services;

namespace UKK_RIFDAH_B.Controllers;

[RoleAuthorize(Roles.Admin)]
public class UsersController(AppDbContext db, ActivityLogger activityLogger) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await db.Users.OrderBy(x => x.FullName).ToListAsync());
    }

    public IActionResult Create() => View(new AppUser());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppUser model, string password)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(password))
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(string.Empty, "Password wajib diisi.");
            }

            return View(model);
        }

        model.PasswordHash = PasswordHelper.Hash(password);
        db.Users.Add(model);
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Create", "Pengguna", $"Menambah pengguna {model.Username} dengan role {model.Role}.");
        TempData["Success"] = "Pengguna berhasil dibuat.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await db.Users.FindAsync(id);
        return user is null ? NotFound() : View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AppUser model, string? password)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existing = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == model.Id);
        if (existing is null)
        {
            return NotFound();
        }

        model.PasswordHash = string.IsNullOrWhiteSpace(password)
            ? existing.PasswordHash
            : PasswordHelper.Hash(password);

        db.Users.Update(model);
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Update", "Pengguna", $"Memperbarui pengguna {model.Username}.");
        TempData["Success"] = "Pengguna berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }
}
