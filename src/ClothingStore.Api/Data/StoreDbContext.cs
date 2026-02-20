using Microsoft.EntityFrameworkCore;
using ClothingStore.Api.Models;

namespace ClothingStore.Api.Data;

public class StoreDbContext : DbContext
{
    public StoreDbContext(DbContextOptions<StoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(100);
            e.Property(p => p.Price).HasPrecision(18, 2);
            e.Property(p => p.Category).IsRequired().HasMaxLength(50);
            e.Property(p => p.Description).HasMaxLength(300);
            e.Property(p => p.StockQuantity).IsRequired();
        });

        modelBuilder.Entity<CartItem>(e =>
        {
            e.HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
