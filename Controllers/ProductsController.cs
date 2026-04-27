using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Data;
using UKK_RIFDAH_B.Filters;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.Models;
using UKK_RIFDAH_B.Services;

namespace UKK_RIFDAH_B.Controllers;

[RoleAuthorize(Roles.Admin, Roles.Manager)]
public class ProductsController(AppDbContext db, ActivityLogger activityLogger) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await db.Products.Include(x => x.Category).OrderBy(x => x.Name).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new Product());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View(model);
        }

        db.Products.Add(model);
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Create", "Produk", $"Menambah produk {model.Name}.", model.Barcode);
        TempData["Success"] = "Produk berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        await LoadCategoriesAsync();
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Product model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View(model);
        }

        db.Products.Update(model);
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Update", "Produk", $"Memperbarui produk {model.Name}.", model.Barcode);
        TempData["Success"] = "Produk berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is not null)
        {
            db.Products.Remove(product);
            await db.SaveChangesAsync();
            await activityLogger.LogAsync("Delete", "Produk", $"Menghapus produk {product.Name}.", product.Barcode);
            TempData["Success"] = "Produk berhasil dihapus.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync()
    {
        ViewBag.Categories = new SelectList(
            await db.Categories.OrderBy(x => x.Name).ToListAsync(),
            "Id",
            "Name");
    }
}
