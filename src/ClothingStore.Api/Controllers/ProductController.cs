using ClothingStore.Api.Dtos;
using ClothingStore.Api.Infrastructure;
using ClothingStore.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>Get all products.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(cancellationToken);
        return Ok(products);
    }

    /// <summary>Add a new product.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] ProductCreateRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(k => k.Key, v => v.Value?.Errors.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(ProblemDetailsHelper.ValidationError("Validation failed", "One or more validation errors occurred.", errors));
        }

        var product = await _productService.CreateAsync(request, cancellationToken);
        if (product == null)
            return BadRequest(ProblemDetailsHelper.BadRequest("Invalid product data", "Name, category, and non-negative price/stock are required."));

        return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
    }
}
