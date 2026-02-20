using System.ComponentModel.DataAnnotations;

namespace ClothingStore.Api.Dtos;

public class CartAddItemRequest
{
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }
}
