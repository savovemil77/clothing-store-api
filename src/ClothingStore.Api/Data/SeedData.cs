using ClothingStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Api.Data;

/// <summary>
/// Idempotent seed: adds sample clothing products only when the Products table is empty.
/// </summary>
public static class SeedData
{
    public static async Task SeedIfEmptyAsync(StoreDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Products.AnyAsync(cancellationToken))
            return;

        var products = new List<Product>
        {
            new() { Name = "Classic White T-Shirt", Price = 24.99m, Category = "Men", Description = "Comfortable cotton tee.", StockQuantity = 50 },
            new() { Name = "Slim Fit Jeans", Price = 59.99m, Category = "Men", Description = "Dark wash denim.", StockQuantity = 30 },
            new() { Name = "Floral Summer Dress", Price = 44.99m, Category = "Women", Description = "Light fabric, knee length.", StockQuantity = 25 },
            new() { Name = "Women's Running Sneakers", Price = 89.99m, Category = "Women", Description = "Breathable mesh, cushioned sole.", StockQuantity = 20 },
            new() { Name = "Kids Hoodie", Price = 34.99m, Category = "Kids", Description = "Soft fleece, unisex.", StockQuantity = 40 },
            new() { Name = "Kids Cotton Shorts", Price = 19.99m, Category = "Kids", Description = "Assorted colors.", StockQuantity = 60 },
            new() { Name = "Leather Belt", Price = 29.99m, Category = "Accessories", Description = "Brown genuine leather.", StockQuantity = 45 },
            new() { Name = "Wool Beanie", Price = 22.99m, Category = "Accessories", Description = "Winter knit cap.", StockQuantity = 35 },
            new() { Name = "Men's Oxford Shirt", Price = 49.99m, Category = "Men", Description = "Formal cotton shirt.", StockQuantity = 28 },
            new() { Name = "Yoga Leggings", Price = 39.99m, Category = "Women", Description = "High waist, stretch fabric.", StockQuantity = 32 }
        };

        db.Products.AddRange(products);
        await db.SaveChangesAsync(cancellationToken);
    }
}
