namespace Order.Application.DTOs;

public class OrderDto
{
	public Guid Id { get; set; }
	public string CustomerId { get; set; } = string.Empty;
	public List<OrderItemDto> Items { get; set; } = new();
	public decimal TotalAmount { get; set; }
	public decimal? DiscountedAmount { get; set; }
	public string Status { get; set; } = string.Empty;
	public string? ErrorMessage { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime? ProcessedAt { get; set; }
}
