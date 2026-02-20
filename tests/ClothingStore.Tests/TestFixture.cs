using System.Data.Common;
using ClothingStore.Api.Data;
using ClothingStore.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Tests;

/// <summary>
/// Builds a fresh SQLite in-memory DbContext and services per test for isolation and real transaction behavior.
/// </summary>
public static class TestFixture
{
    private static int _dbCounter;

    public static (StoreDbContext Db, IProductService ProductService, ICartService CartService, IOrderService OrderService) Create()
    {
        var dbName = $"TestDb_{Interlocked.Increment(ref _dbCounter)}";
        var connection = new SqliteConnection($"Data Source=file:{dbName}?mode=memory&cache=shared");
        connection.Open();

        var options = new DbContextOptionsBuilder<StoreDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new StoreDbContext(options);
        db.Database.EnsureCreated();

        var cartService = new CartService(db);
        var orderService = new OrderService(db, cartService);
        var productService = new ProductService(db);

        return (db, productService, cartService, orderService);
    }
}
