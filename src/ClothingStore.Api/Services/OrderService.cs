using ClothingStore.Api.Data;
using ClothingStore.Api.Dtos;
using ClothingStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Api.Services;

public class OrderService : IOrderService
{
    private readonly StoreDbContext _db;
    private readonly ICartService _cartService;

    public OrderService(StoreDbContext db, ICartService cartService)
    {
        _db = db;
        _cartService = cartService;
    }

    public async Task<(OrderResponse? Order, string? Error)> CreateOrderFromCartAsync(CancellationToken cancellationToken = default)
    {
        var cartItems = await _cartService.GetCartItemsForOrderAsync(cancellationToken);
        if (cartItems.Count == 0)
            return (null, "Cart is empty. Add items before creating an order.");

        foreach (var item in cartItems)
        {
            if (item.StockQuantity < item.Quantity)
                return (null, $"Insufficient stock for product ID {item.ProductId}. Available: {item.StockQuantity}, requested: {item.Quantity}.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var item in cartItems)
            {
                var product = await _db.Products.FindAsync(new object[] { item.ProductId }, cancellationToken);
                if (product == null || product.StockQuantity < item.Quantity)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return (null, product == null
                        ? $"Product ID {item.ProductId} not found."
                        : $"Insufficient stock for product ID {item.ProductId}. Available: {product.StockQuantity}, requested: {item.Quantity}.");
                }
                product.StockQuantity -= item.Quantity;
            }

            var totalPrice = cartItems.Sum(x => x.Price * x.Quantity);
            var order = new Order { TotalPrice = totalPrice, Date = DateTime.UtcNow };
            _db.Orders.Add(order);
            await _db.SaveChangesAsync(cancellationToken);
            await _cartService.ClearCartAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return (new OrderResponse { Id = order.Id, TotalPrice = order.TotalPrice, Date = order.Date }, null);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<IReadOnlyList<OrderResponse>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Orders
            .OrderByDescending(o => o.Date)
            .Select(o => new OrderResponse { Id = o.Id, TotalPrice = o.TotalPrice, Date = o.Date })
            .ToListAsync(cancellationToken);
    }
}
