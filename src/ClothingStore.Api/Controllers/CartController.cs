using ClothingStore.Api.Dtos;
using ClothingStore.Api.Infrastructure;
using ClothingStore.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>Add a product to the cart (or increase quantity if already present). Validates stock.</summary>
    [HttpPost("items")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddItem([FromBody] CartAddItemRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(k => k.Key, v => v.Value?.Errors.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(ProblemDetailsHelper.ValidationError("Validation failed", "One or more validation errors occurred.", errors));
        }

        var (success, error) = await _cartService.AddItemAsync(request, cancellationToken);
        if (!success)
        {
            if (error == "Product not found.")
                return NotFound(ProblemDetailsHelper.NotFound("Product not found", error));
            return BadRequest(ProblemDetailsHelper.BadRequest("Cannot add to cart", error!));
        }

        return NoContent();
    }

    /// <summary>Get current cart contents with product details and totals.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CartResponse>> GetCart(CancellationToken cancellationToken)
    {
        var cart = await _cartService.GetCartAsync(cancellationToken);
        return Ok(cart);
    }
}
