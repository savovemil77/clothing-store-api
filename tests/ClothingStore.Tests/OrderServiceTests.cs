using ClothingStore.Api.Dtos;
using FluentAssertions;

namespace ClothingStore.Tests;

public class OrderServiceTests
{
    [Fact]
    public async Task CreateOrderFromCartAsync_WhenCartEmpty_ReturnsError()
    {
        var (_, _, _, orderService) = TestFixture.Create();

        var (order, error) = await orderService.CreateOrderFromCartAsync();

        order.Should().BeNull();
        error.Should().NotBeNullOrEmpty();
        error.Should().Contain("empty");
    }

    [Fact]
    public async Task CreateOrderFromCartAsync_WhenInsufficientStockAtCheckout_ReturnsErrorAndDoesNotChangeStock()
    {
        var (db, productService, cartService, orderService) = TestFixture.Create();
        var p = await productService.CreateAsync(new ProductCreateRequest { Name = "Shirt", Price = 10m, Category = "Men", StockQuantity = 5 });
        p.Should().NotBeNull();
        await cartService.AddItemAsync(new CartAddItemRequest { ProductId = p!.Id, Quantity = 2 });
        var productEntity = await db.Products.FindAsync(p.Id);
        productEntity!.StockQuantity = 1;
        await db.SaveChangesAsync();

        var (order, error) = await orderService.CreateOrderFromCartAsync();

        order.Should().BeNull();
        error.Should().Contain("Insufficient stock");

        var productAfter = await productService.GetByIdAsync(p.Id);
        productAfter.Should().NotBeNull();
        productAfter!.StockQuantity.Should().Be(1);

        var cartAfter = await cartService.GetCartAsync();
        cartAfter.Items.Should().ContainSingle();
    }

    [Fact]
    public async Task CreateOrderFromCartAsync_WithItems_CalculatesTotalDeductsStockAndClearsCart()
    {
        var (_, productService, cartService, orderService) = TestFixture.Create();
        var p1 = await productService.CreateAsync(new ProductCreateRequest { Name = "A", Price = 10m, Category = "Men", StockQuantity = 100 });
        var p2 = await productService.CreateAsync(new ProductCreateRequest { Name = "B", Price = 5m, Category = "Women", StockQuantity = 50 });
        p1.Should().NotBeNull();
        p2.Should().NotBeNull();

        await cartService.AddItemAsync(new CartAddItemRequest { ProductId = p1!.Id, Quantity = 2 });
        await cartService.AddItemAsync(new CartAddItemRequest { ProductId = p2!.Id, Quantity = 1 });

        var (order, error) = await orderService.CreateOrderFromCartAsync();

        error.Should().BeNull();
        order.Should().NotBeNull();
        order!.TotalPrice.Should().Be(25m);

        var cartAfter = await cartService.GetCartAsync();
        cartAfter.Items.Should().BeEmpty();
        cartAfter.CartTotal.Should().Be(0);

        var prod1After = await productService.GetByIdAsync(p1.Id);
        var prod2After = await productService.GetByIdAsync(p2.Id);
        prod1After!.StockQuantity.Should().Be(98);
        prod2After!.StockQuantity.Should().Be(49);

        var allOrders = await orderService.GetAllOrdersAsync();
        allOrders.Should().ContainSingle();
        allOrders[0].TotalPrice.Should().Be(25m);
    }

    [Fact]
    public async Task CreateOrderFromCartAsync_WhenOneItemInsufficientStockAtCheckout_DoesNotChangeAnyStockOrCart()
    {
        var (db, productService, cartService, orderService) = TestFixture.Create();
        var p1 = await productService.CreateAsync(new ProductCreateRequest { Name = "A", Price = 10m, Category = "Men", StockQuantity = 100 });
        var p2 = await productService.CreateAsync(new ProductCreateRequest { Name = "B", Price = 5m, Category = "Women", StockQuantity = 5 });
        p1.Should().NotBeNull();
        p2.Should().NotBeNull();

        await cartService.AddItemAsync(new CartAddItemRequest { ProductId = p1!.Id, Quantity = 2 });
        await cartService.AddItemAsync(new CartAddItemRequest { ProductId = p2!.Id, Quantity = 1 });
        var p2Entity = await db.Products.FindAsync(p2.Id);
        p2Entity!.StockQuantity = 0;
        await db.SaveChangesAsync();

        var (order, error) = await orderService.CreateOrderFromCartAsync();

        order.Should().BeNull();
        error.Should().Contain("Insufficient stock");

        var prod1After = await productService.GetByIdAsync(p1.Id);
        var prod2After = await productService.GetByIdAsync(p2.Id);
        prod1After!.StockQuantity.Should().Be(100);
        prod2After!.StockQuantity.Should().Be(0);

        var cartAfter = await cartService.GetCartAsync();
        cartAfter.Items.Should().HaveCount(2);
        var ordersAfter = await orderService.GetAllOrdersAsync();
        ordersAfter.Should().BeEmpty();
    }
}
