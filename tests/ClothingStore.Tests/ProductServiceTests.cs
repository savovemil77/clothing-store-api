using ClothingStore.Api.Dtos;
using FluentAssertions;

namespace ClothingStore.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenNameIsEmpty_ReturnsNull()
    {
        var (_, productService, _, _) = TestFixture.Create();
        var request = new ProductCreateRequest { Name = "", Price = 10, Category = "Men", StockQuantity = 5 };

        var result = await productService.CreateAsync(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_WhenNameIsWhitespace_ReturnsNull()
    {
        var (_, productService, _, _) = TestFixture.Create();
        var request = new ProductCreateRequest { Name = "   ", Price = 10, Category = "Men", StockQuantity = 5 };

        var result = await productService.CreateAsync(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_WhenCategoryIsEmpty_ReturnsNull()
    {
        var (_, productService, _, _) = TestFixture.Create();
        var request = new ProductCreateRequest { Name = "Shirt", Price = 10, Category = "", StockQuantity = 5 };

        var result = await productService.CreateAsync(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_WhenPriceIsNegative_ReturnsNull()
    {
        var (_, productService, _, _) = TestFixture.Create();
        var request = new ProductCreateRequest { Name = "Shirt", Price = -1, Category = "Men", StockQuantity = 5 };

        var result = await productService.CreateAsync(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_WhenStockQuantityIsNegative_ReturnsNull()
    {
        var (_, productService, _, _) = TestFixture.Create();
        var request = new ProductCreateRequest { Name = "Shirt", Price = 10, Category = "Men", StockQuantity = -1 };

        var result = await productService.CreateAsync(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ReturnsCreatedProduct()
    {
        var (_, productService, _, _) = TestFixture.Create();
        var request = new ProductCreateRequest
        {
            Name = "Blue T-Shirt",
            Price = 19.99m,
            Category = "Men",
            Description = "Cotton",
            StockQuantity = 50
        };

        var result = await productService.CreateAsync(request);

        result.Should().NotBeNull();
        result!.Id.Should().BeGreaterThan(0);
        result.Name.Should().Be("Blue T-Shirt");
        result.Price.Should().Be(19.99m);
        result.Category.Should().Be("Men");
        result.Description.Should().Be("Cotton");
        result.StockQuantity.Should().Be(50);
    }
}
