namespace ClothingStore.Api.Dtos;

public class CartResponse
{
    public List<CartItemDto> Items { get; set; } = new();
    public decimal CartTotal { get; set; }
}
