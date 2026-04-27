using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Data;
using UKK_RIFDAH_B.Filters;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.Models;
using UKK_RIFDAH_B.Services;
using UKK_RIFDAH_B.ViewModels;

namespace UKK_RIFDAH_B.Controllers;

[RoleAuthorize(Roles.Admin, Roles.Petugas, Roles.Manager)]
public class SalesController(AppDbContext db, ActivityLogger activityLogger) : Controller
{
    [RoleAuthorize(Roles.Admin, Roles.Petugas)]
    public async Task<IActionResult> Create()
    {
        var cashierId = HttpContext.Session.GetInt32(SessionKeys.UserId) ?? 0;
        var sale = new Sale
        {
            InvoiceNumber = $"INV-{DateTime.Now:yyyyMMddHHmmss}",
            CashierId = cashierId
        };

        db.Sales.Add(sale);
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Create", "Transaksi", $"Membuat draft transaksi {sale.InvoiceNumber}.", sale.InvoiceNumber);
        return RedirectToAction(nameof(Checkout), new { id = sale.Id });
    }

    [RoleAuthorize(Roles.Admin, Roles.Petugas)]
    public async Task<IActionResult> Checkout(int id)
    {
        var sale = await db.Sales
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .Include(x => x.Cashier)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (sale is null)
        {
            return NotFound();
        }

        var model = new SaleCheckoutViewModel
        {
            Sale = sale,
            ProductOptions = await db.Products
                .Include(x => x.Category)
                .Where(x => x.IsActive && x.Stock > 0)
                .OrderBy(x => x.Name)
                .ToListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RoleAuthorize(Roles.Admin, Roles.Petugas)]
    public async Task<IActionResult> AddItem(int saleId, int? productId, string? barcode, int quantity = 1)
    {
        var sale = await db.Sales.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == saleId);
        if (sale is null || sale.Status != "Draft")
        {
            TempData["Error"] = "Transaksi draft tidak ditemukan.";
            return RedirectToAction(nameof(History));
        }

        Product? product = null;
        if (productId.HasValue && productId > 0)
        {
            product = await db.Products.FindAsync(productId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(barcode))
        {
            product = await db.Products.FirstOrDefaultAsync(x => x.Barcode == barcode);
        }

        if (product is null)
        {
            TempData["Error"] = "Produk tidak ditemukan.";
            return RedirectToAction(nameof(Checkout), new { id = saleId });
        }

        if (product.Stock < quantity)
        {
            TempData["Error"] = "Stok produk tidak mencukupi.";
            return RedirectToAction(nameof(Checkout), new { id = saleId });
        }

        var item = sale.Items.FirstOrDefault(x => x.ProductId == product.Id);
        if (item is null)
        {
            item = new SaleItem
            {
                SaleId = saleId,
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = quantity,
                DiscountPercent = product.DiscountPercent
            };
            item.Total = CalculateLineTotal(item.UnitPrice, item.Quantity, item.DiscountPercent);
            db.SaleItems.Add(item);
        }
        else
        {
            item.Quantity += quantity;
            item.Total = CalculateLineTotal(item.UnitPrice, item.Quantity, item.DiscountPercent);
        }

        await RecalculateSaleAsync(saleId);
        await activityLogger.LogAsync("Add Item", "Transaksi", $"Menambahkan {product.Name} x{quantity} ke {sale.InvoiceNumber}.", sale.InvoiceNumber);
        TempData["Success"] = "Produk masuk ke keranjang.";
        return RedirectToAction(nameof(Checkout), new { id = saleId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RoleAuthorize(Roles.Admin, Roles.Petugas)]
    public async Task<IActionResult> UpdateQuantity(int saleId, int itemId, int quantity)
    {
        var item = await db.SaleItems.Include(x => x.Product).FirstOrDefaultAsync(x => x.Id == itemId && x.SaleId == saleId);
        if (item is null)
        {
            return RedirectToAction(nameof(Checkout), new { id = saleId });
        }

        quantity = Math.Max(1, quantity);
        if (item.Product is not null && quantity > item.Product.Stock)
        {
            TempData["Error"] = "Jumlah melebihi stok.";
            return RedirectToAction(nameof(Checkout), new { id = saleId });
        }

        item.Quantity = quantity;
        item.Total = CalculateLineTotal(item.UnitPrice, item.Quantity, item.DiscountPercent);
        await RecalculateSaleAsync(saleId);
        var sale = await db.Sales.FindAsync(saleId);
        await activityLogger.LogAsync("Update Item", "Transaksi", $"Mengubah qty {item.ProductName} menjadi {quantity}.", sale?.InvoiceNumber);
        return RedirectToAction(nameof(Checkout), new { id = saleId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RoleAuthorize(Roles.Admin, Roles.Petugas)]
    public async Task<IActionResult> RemoveItem(int saleId, int itemId)
    {
        var item = await db.SaleItems.FirstOrDefaultAsync(x => x.Id == itemId && x.SaleId == saleId);
        if (item is not null)
        {
            var sale = await db.Sales.FindAsync(saleId);
            var productName = item.ProductName;
            db.SaleItems.Remove(item);
            await RecalculateSaleAsync(saleId);
            await activityLogger.LogAsync("Remove Item", "Transaksi", $"Menghapus {productName} dari keranjang.", sale?.InvoiceNumber);
            TempData["Success"] = "Item keranjang dihapus.";
        }

        return RedirectToAction(nameof(Checkout), new { id = saleId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RoleAuthorize(Roles.Admin, Roles.Petugas)]
    public async Task<IActionResult> Complete(int saleId, string? customerName, string? memberEmail, string? tableNumber, decimal extraDiscount, decimal paidAmount, string? notes)
    {
        var sale = await db.Sales.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == saleId);
        if (sale is null || sale.Status != "Draft")
        {
            TempData["Error"] = "Transaksi draft tidak ditemukan.";
            return RedirectToAction(nameof(History));
        }

        if (sale.Items.Count == 0)
        {
            TempData["Error"] = "Keranjang masih kosong.";
            return RedirectToAction(nameof(Checkout), new { id = saleId });
        }

        foreach (var item in sale.Items)
        {
            var product = await db.Products.FindAsync(item.ProductId);
            if (product is null || product.Stock < item.Quantity)
            {
                TempData["Error"] = $"Stok produk {item.ProductName} tidak cukup.";
                return RedirectToAction(nameof(Checkout), new { id = saleId });
            }
        }

        sale.CustomerName = customerName;
        sale.MemberEmail = memberEmail;
        sale.TableNumber = tableNumber;
        sale.Notes = notes;
        sale.DiscountAmount += Math.Max(0, extraDiscount);
        sale.Total = Math.Max(0, sale.Subtotal - sale.DiscountAmount);
        sale.PaidAmount = paidAmount;
        sale.ChangeAmount = paidAmount - sale.Total;

        if (sale.ChangeAmount < 0)
        {
            TempData["Error"] = "Nominal bayar kurang dari total.";
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Checkout), new { id = saleId });
        }

        foreach (var item in sale.Items)
        {
            var product = await db.Products.FindAsync(item.ProductId);
            if (product is not null)
            {
                product.Stock -= item.Quantity;
            }
        }

        sale.Status = "Completed";
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Checkout", "Transaksi", $"Menyelesaikan transaksi {sale.InvoiceNumber} dengan total {sale.Total}.", sale.InvoiceNumber);

        TempData["Success"] = $"Transaksi {sale.InvoiceNumber} berhasil disimpan.";
        return RedirectToAction(nameof(Detail), new { id = saleId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RoleAuthorize(Roles.Admin, Roles.Petugas)]
    public async Task<IActionResult> CancelDraft(int saleId)
    {
        var sale = await db.Sales.FindAsync(saleId);
        if (sale is null || sale.Status != "Draft")
        {
            TempData["Error"] = "Draft tidak ditemukan.";
            return RedirectToAction(nameof(History));
        }

        sale.Status = "Cancelled";
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Cancel", "Transaksi", $"Membatalkan draft {sale.InvoiceNumber}.", sale.InvoiceNumber);
        TempData["Success"] = "Belanja dibatalkan.";
        return RedirectToAction(nameof(History));
    }

    public async Task<IActionResult> History(string? cashierName, DateTime? startDate, DateTime? endDate)
    {
        var role = HttpContext.Session.GetString(SessionKeys.Role);
        var currentUserId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        var query = db.Sales
            .Include(x => x.Cashier)
            .OrderByDescending(x => x.CreatedAt)
            .AsQueryable();

        if (role == Roles.Petugas && currentUserId.HasValue)
        {
            query = query.Where(x => x.CashierId == currentUserId.Value);
        }

        if (!string.IsNullOrWhiteSpace(cashierName))
        {
            query = query.Where(x => x.Cashier != null && x.Cashier.FullName == cashierName);
        }

        if (startDate.HasValue)
        {
            query = query.Where(x => x.CreatedAt.Date >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            query = query.Where(x => x.CreatedAt.Date <= endDate.Value.Date);
        }

        var model = new SalesHistoryViewModel
        {
            CashierName = cashierName,
            StartDate = startDate,
            EndDate = endDate,
            Sales = await query.ToListAsync(),
            CashierOptions = await db.Users
                .Where(x => x.Role == Roles.Petugas || x.Role == Roles.Admin)
                .OrderBy(x => x.FullName)
                .Select(x => x.FullName)
                .Distinct()
                .ToListAsync()
        };

        if (role == Roles.Petugas)
        {
            model.CashierOptions = model.CashierOptions
                .Where(x => x == HttpContext.Session.GetString(SessionKeys.FullName))
                .ToList();
        }

        return View(model);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var sale = await db.Sales
            .Include(x => x.Items)
            .Include(x => x.Cashier)
            .FirstOrDefaultAsync(x => x.Id == id);

        return sale is null ? NotFound() : View(sale);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RoleAuthorize(Roles.Admin, Roles.Petugas)]
    public async Task<IActionResult> MarkPrinted(int id)
    {
        var sale = await db.Sales.FindAsync(id);
        if (sale is not null)
        {
            sale.IsPrinted = true;
            await db.SaveChangesAsync();
            await activityLogger.LogAsync("Print", "Transaksi", $"Menandai struk {sale.InvoiceNumber} sebagai printed.", sale.InvoiceNumber);
            TempData["Success"] = "Status struk diubah menjadi printed.";
        }

        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RoleAuthorize(Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var sale = await db.Sales.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        if (sale is null)
        {
            return RedirectToAction(nameof(History));
        }

        if (sale.IsPrinted)
        {
            TempData["Error"] = "Transaksi yang struknya sudah printed tidak boleh dihapus.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        db.SaleItems.RemoveRange(sale.Items);
        db.Sales.Remove(sale);
        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Delete", "Transaksi", $"Menghapus transaksi {sale.InvoiceNumber}.", sale.InvoiceNumber);
        TempData["Success"] = "Transaksi berhasil dihapus.";
        return RedirectToAction(nameof(History));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RoleAuthorize(Roles.Admin, Roles.Petugas)]
    public async Task<IActionResult> RequestDelete(int saleId, string reason)
    {
        var sale = await db.Sales.FindAsync(saleId);
        var userId = HttpContext.Session.GetInt32(SessionKeys.UserId) ?? 0;

        if (sale is null)
        {
            return RedirectToAction(nameof(History));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            TempData["Error"] = "Alasan permintaan hapus wajib diisi.";
            return RedirectToAction(nameof(Detail), new { id = saleId });
        }

        db.DeletionRequests.Add(new DeletionRequest
        {
            SaleId = saleId,
            RequestedById = userId,
            Reason = reason.Trim()
        });

        await db.SaveChangesAsync();
        await activityLogger.LogAsync("Request Delete", "Transaksi", $"Mengajukan hapus transaksi {sale.InvoiceNumber}. Alasan: {reason}", sale.InvoiceNumber);
        TempData["Success"] = "Permintaan hapus data dicatat.";
        return RedirectToAction(nameof(Detail), new { id = saleId });
    }

    [RoleAuthorize(Roles.Admin)]
    public async Task<IActionResult> DeleteRequests()
    {
        var requests = await db.DeletionRequests
            .Include(x => x.Sale)
            .Include(x => x.RequestedBy)
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync();

        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RoleAuthorize(Roles.Admin)]
    public async Task<IActionResult> UpdateDeleteRequest(int id, string status)
    {
        var request = await db.DeletionRequests.FindAsync(id);
        if (request is not null)
        {
            request.Status = status;
            await db.SaveChangesAsync();
            await activityLogger.LogAsync("Update Delete Request", "Transaksi", $"Mengubah status permintaan hapus menjadi {status}.", request.SaleId.ToString());
            TempData["Success"] = "Status permintaan hapus diperbarui.";
        }

        return RedirectToAction(nameof(DeleteRequests));
    }

    private static decimal CalculateLineTotal(decimal price, int quantity, decimal discountPercent)
    {
        var subtotal = price * quantity;
        return subtotal - (subtotal * (discountPercent / 100m));
    }

    private async Task RecalculateSaleAsync(int saleId)
    {
        var sale = await db.Sales.Include(x => x.Items).FirstAsync(x => x.Id == saleId);
        sale.Subtotal = sale.Items.Sum(x => x.Total);
        sale.Total = Math.Max(0, sale.Subtotal - sale.DiscountAmount);
        await db.SaveChangesAsync();
    }
}
