using ClothingStore.Api.Dtos;

namespace ClothingStore.Api.Services;

public interface IOrderService
{
    Task<(OrderResponse? Order, string? Error)> CreateOrderFromCartAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderResponse>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
}
