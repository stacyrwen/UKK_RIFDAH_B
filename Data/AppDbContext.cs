using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Models;

namespace UKK_RIFDAH_B.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<DeletionRequest> DeletionRequests => Set<DeletionRequest>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasIndex(x => x.Username).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(x => x.Barcode).IsUnique();
        modelBuilder.Entity<Sale>().HasIndex(x => x.InvoiceNumber).IsUnique();

        modelBuilder.Entity<Product>().Property(x => x.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Product>().Property(x => x.DiscountPercent).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(x => x.Subtotal).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(x => x.DiscountAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(x => x.Total).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(x => x.PaidAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(x => x.ChangeAmount).HasPrecision(18, 2);
        modelBuilder.Entity<SaleItem>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<SaleItem>().Property(x => x.DiscountPercent).HasPrecision(18, 2);
        modelBuilder.Entity<SaleItem>().Property(x => x.Total).HasPrecision(18, 2);

        base.OnModelCreating(modelBuilder);
    }
}
