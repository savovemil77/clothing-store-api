using ClothingStore.Api.Data;
using ClothingStore.Api.Dtos;
using ClothingStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Api.Services;

public class ProductService : IProductService
{
    private readonly StoreDbContext _db;

    public ProductService(StoreDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Products
            .OrderBy(p => p.Id)
            .Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Category = p.Category,
                Description = p.Description,
                StockQuantity = p.StockQuantity
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductResponse?> CreateAsync(ProductCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return null;
        if (string.IsNullOrWhiteSpace(request.Category))
            return null;
        if (request.Price < 0 || request.StockQuantity < 0)
            return null;

        var product = new Product
        {
            Name = request.Name.Trim(),
            Price = request.Price,
            Category = request.Category.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            StockQuantity = request.StockQuantity
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync(cancellationToken);

        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Category = product.Category,
            Description = product.Description,
            StockQuantity = product.StockQuantity
        };
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Products.FindAsync(new object[] { id }, cancellationToken);
    }
}
