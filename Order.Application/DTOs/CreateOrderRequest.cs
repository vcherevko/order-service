namespace Order.Application.DTOs;

public class CreateOrderRequest
{
	public string CustomerId { get; set; } = string.Empty;
	public List<OrderItemDto> Items { get; set; } = new();
}
