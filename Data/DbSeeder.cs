using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.Models;

namespace UKK_RIFDAH_B.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new AppUser
                {
                    FullName = "Administrator POS",
                    Username = "admin",
                    PasswordHash = PasswordHelper.Hash("admin123"),
                    Role = Roles.Admin
                },
                new AppUser
                {
                    FullName = "Petugas Kasir",
                    Username = "petugas",
                    PasswordHash = PasswordHelper.Hash("petugas123"),
                    Role = Roles.Petugas
                },
                new AppUser
                {
                    FullName = "Manager Cafe",
                    Username = "manager",
                    PasswordHash = PasswordHelper.Hash("manager123"),
                    Role = Roles.Manager
                });
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Makanan", Description = "Menu utama restoran" },
                new Category { Name = "Minuman", Description = "Kopi, teh, dan jus" },
                new Category { Name = "Snack", Description = "Cemilan dan dessert" });
            await db.SaveChangesAsync();
        }

        if (!await db.Products.AnyAsync())
        {
            var categories = await db.Categories.ToListAsync();
            db.Products.AddRange(
                new Product
                {
                    Name = "Nasi Goreng Spesial",
                    Barcode = "899100000001",
                    Price = 25000,
                    Stock = 40,
                    DiscountPercent = 0,
                    CategoryId = categories.First(x => x.Name == "Makanan").Id
                },
                new Product
                {
                    Name = "Es Teh Manis",
                    Barcode = "899100000002",
                    Price = 8000,
                    Stock = 80,
                    DiscountPercent = 5,
                    CategoryId = categories.First(x => x.Name == "Minuman").Id
                },
                new Product
                {
                    Name = "Kentang Goreng",
                    Barcode = "899100000003",
                    Price = 15000,
                    Stock = 35,
                    DiscountPercent = 10,
                    CategoryId = categories.First(x => x.Name == "Snack").Id
                });
        }

        await db.SaveChangesAsync();
    }
}
