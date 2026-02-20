using ClothingStore.Api.Dtos;
using ClothingStore.Api.Infrastructure;
using ClothingStore.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>Create an order from the current cart. Deducts stock, clears cart. All-or-nothing transaction.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderResponse>> Create(CancellationToken cancellationToken)
    {
        var (order, error) = await _orderService.CreateOrderFromCartAsync(cancellationToken);
        if (order == null)
            return BadRequest(ProblemDetailsHelper.BadRequest("Cannot create order", error!));

        return CreatedAtAction(nameof(GetAll), new { id = order.Id }, order);
    }

    /// <summary>Get all orders (most recent first).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrderResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetAllOrdersAsync(cancellationToken);
        return Ok(orders);
    }
}
