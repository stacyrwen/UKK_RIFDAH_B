using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Data;
using UKK_RIFDAH_B.Filters;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.Models;
using UKK_RIFDAH_B.Services;

namespace UKK_RIFDAH_B.Controllers;

[RoleAuthorize(Roles.Admin, Roles.Manager)]
public class CategoriesController(AppDbContext db, ActivityLogger activityLogger) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await db.Categories.OrderBy(x => x.Name).ToListAsync());
    }

    public IActionResult Create() => View(new Category());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        db.Categories.Add(model);
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Create", "Kategori", $"Menambah kategori {model.Name}.");
        TempData["Success"] = "Kategori berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Category model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        db.Categories.Update(model);
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Update", "Kategori", $"Memperbarui kategori {model.Name}.");
        TempData["Success"] = "Kategori berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is not null)
        {
            db.Categories.Remove(category);
            await db.SaveChangesAsync();
            await activityLogger.LogAsync("Delete", "Kategori", $"Menghapus kategori {category.Name}.");
            TempData["Success"] = "Kategori berhasil dihapus.";
        }

        return RedirectToAction(nameof(Index));
    }
}
