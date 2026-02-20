using ClothingStore.Api.Dtos;

namespace ClothingStore.Api.Services;

public interface ICartService
{
    Task<(bool Success, string? Error)> AddItemAsync(CartAddItemRequest request, CancellationToken cancellationToken = default);
    Task<CartResponse> GetCartAsync(CancellationToken cancellationToken = default);
    Task ClearCartAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CartItemForOrder>> GetCartItemsForOrderAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Internal DTO for order creation: product id, current price, quantity, and current stock.
/// </summary>
public record CartItemForOrder(int ProductId, decimal Price, int Quantity, int StockQuantity);
