using ClothingStore.Api.Data;
using ClothingStore.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Api.Services;

public class CartService : ICartService
{
    private readonly StoreDbContext _db;

    public CartService(StoreDbContext db)
    {
        _db = db;
    }

    public async Task<(bool Success, string? Error)> AddItemAsync(CartAddItemRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Quantity < 1)
            return (false, "Quantity must be at least 1.");

        var product = await _db.Products.FindAsync(new object[] { request.ProductId }, cancellationToken);
        if (product == null)
            return (false, "Product not found.");

        var currentInCart = await _db.CartItems
            .Where(ci => ci.ProductId == request.ProductId)
            .SumAsync(ci => ci.Quantity, cancellationToken);
        var totalRequested = currentInCart + request.Quantity;
        if (product.StockQuantity < totalRequested)
            return (false, $"Insufficient stock. Available: {product.StockQuantity}, requested (including cart): {totalRequested}.");

        var existing = await _db.CartItems
            .Include(ci => ci.Product)
            .FirstOrDefaultAsync(ci => ci.ProductId == request.ProductId, cancellationToken);

        if (existing != null)
            existing.Quantity += request.Quantity;
        else
            _db.CartItems.Add(new Models.CartItem { ProductId = request.ProductId, Quantity = request.Quantity });

        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<CartResponse> GetCartAsync(CancellationToken cancellationToken = default)
    {
        var items = await _db.CartItems
            .Include(ci => ci.Product)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(ci => new CartItemDto
        {
            ProductId = ci.ProductId,
            ProductName = ci.Product.Name,
            UnitPrice = ci.Product.Price,
            Quantity = ci.Quantity,
            LineTotal = ci.Product.Price * ci.Quantity
        }).ToList();

        return new CartResponse { Items = dtos, CartTotal = dtos.Sum(d => d.LineTotal) };
    }

    public async Task ClearCartAsync(CancellationToken cancellationToken = default)
    {
        var all = await _db.CartItems.ToListAsync(cancellationToken);
        _db.CartItems.RemoveRange(all);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CartItemForOrder>> GetCartItemsForOrderAsync(CancellationToken cancellationToken = default)
    {
        var items = await _db.CartItems
            .Include(ci => ci.Product)
            .ToListAsync(cancellationToken);
        return items.Select(ci => new CartItemForOrder(ci.ProductId, ci.Product.Price, ci.Quantity, ci.Product.StockQuantity)).ToList();
    }
}
