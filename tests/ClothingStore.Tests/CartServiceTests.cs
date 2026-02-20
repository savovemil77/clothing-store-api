using ClothingStore.Api.Dtos;
using FluentAssertions;

namespace ClothingStore.Tests;

public class CartServiceTests
{
    [Fact]
    public async Task AddItemAsync_WhenProductIdInvalid_ReturnsError()
    {
        var (_, productService, cartService, _) = TestFixture.Create();
        await productService.CreateAsync(new ProductCreateRequest { Name = "Shirt", Price = 10m, Category = "Men", StockQuantity = 10 });

        var (success, error) = await cartService.AddItemAsync(new CartAddItemRequest { ProductId = 999, Quantity = 1 });

        success.Should().BeFalse();
        error.Should().Contain("not found");
    }

    [Fact]
    public async Task AddItemAsync_WhenQuantityExceedsStock_ReturnsError()
    {
        var (_, productService, cartService, _) = TestFixture.Create();
        var product = await productService.CreateAsync(new ProductCreateRequest { Name = "Shirt", Price = 10m, Category = "Men", StockQuantity = 5 });
        product.Should().NotBeNull();

        var (success, error) = await cartService.AddItemAsync(new CartAddItemRequest { ProductId = product!.Id, Quantity = 10 });

        success.Should().BeFalse();
        error.Should().Contain("Insufficient stock");
    }

    [Fact]
    public async Task AddItemAsync_SameProductTwice_IncreasesQuantityAndRespectsStock()
    {
        var (_, productService, cartService, _) = TestFixture.Create();
        var product = await productService.CreateAsync(new ProductCreateRequest { Name = "Shirt", Price = 10m, Category = "Men", StockQuantity = 20 });
        product.Should().NotBeNull();
        var productId = product!.Id;

        await cartService.AddItemAsync(new CartAddItemRequest { ProductId = productId, Quantity = 2 });
        await cartService.AddItemAsync(new CartAddItemRequest { ProductId = productId, Quantity = 3 });

        var cart = await cartService.GetCartAsync();
        cart.Items.Should().ContainSingle();
        cart.Items[0].Quantity.Should().Be(5);
        cart.Items[0].LineTotal.Should().Be(50m);
        cart.CartTotal.Should().Be(50m);
    }
}
