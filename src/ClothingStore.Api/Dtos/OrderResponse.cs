namespace ClothingStore.Api.Dtos;

public class OrderResponse
{
    public int Id { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime Date { get; set; }
}
