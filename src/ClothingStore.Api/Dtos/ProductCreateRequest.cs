using System.ComponentModel.DataAnnotations;

namespace ClothingStore.Api.Dtos;

public class ProductCreateRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Price must be >= 0.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(50, MinimumLength = 1)]
    public string Category { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "StockQuantity must be >= 0.")]
    public int StockQuantity { get; set; }
}
