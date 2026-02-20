using ClothingStore.Api.Dtos;
using ClothingStore.Api.Models;

namespace ClothingStore.Api.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProductResponse?> CreateAsync(ProductCreateRequest request, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
