using Order.Application.DTOs;

namespace Order.Application.Commands;

public class CreateOrderCommand
{
	public string CustomerId { get; set; } = string.Empty;
	public List<OrderItemDto> Items { get; set; } = new();
}
