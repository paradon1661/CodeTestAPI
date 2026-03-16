namespace MyApi.DTOs.Responses;

public class CartResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public List<CartItemResponse> Items { get; set; } = new();
    public decimal Total => Items.Sum(x => x.Subtotal);
}
