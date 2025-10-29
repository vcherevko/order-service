using Order.Domain.Enums;
using Order.Domain.ValueObjects;

namespace Order.Domain.Entities;

public class OrderEntity
{
	public Guid Id { get; private set; }
	public string CustomerId { get; private set; }
	public List<OrderItem> Items { get; private set; }
	public decimal TotalAmount { get; private set; }
	public decimal? DiscountedAmount { get; private set; }
	public OrderStatus Status { get; private set; }
	public string? ErrorMessage { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime? ProcessedAt { get; private set; }

	private OrderEntity() { } // EF Core workaround: parameterless constructor for materialization

	public OrderEntity(string customerId, List<OrderItem> items)
	{
		if (string.IsNullOrWhiteSpace(customerId))
		{
			throw new ArgumentException("CustomerId cannot be empty.", nameof(customerId));
		}

		if (items == null || items.Count == 0)
		{
			throw new ArgumentException("Order must have at least one item.", nameof(items));
		}

		Id = Guid.NewGuid();
		CustomerId = customerId;
		Items = items;
		TotalAmount = items.Sum(item => item.TotalPrice);
		Status = OrderStatus.Pending;
		CreatedAt = DateTime.UtcNow;
	}

	public void ApplyDiscount(decimal discountPercentage)
	{
		if (discountPercentage < 0 || discountPercentage > 100)
		{
			throw new ArgumentException("Discount percentage must be between 0 and 100.", nameof(discountPercentage));
		}

		var discountAmount = TotalAmount * (discountPercentage / 100);
		DiscountedAmount = TotalAmount - discountAmount;
	}

	public void MarkAsProcessing()
	{
		Status = OrderStatus.Processing;
	}

	public void MarkAsProcessed()
	{
		Status = OrderStatus.Processed;
		ProcessedAt = DateTime.UtcNow;
	}

	public void MarkAsFailed(string errorMessage)
	{
		if (string.IsNullOrWhiteSpace(errorMessage))
		{
			throw new ArgumentException("Error message cannot be empty.", nameof(errorMessage));
		}

		Status = OrderStatus.Failed;
		ErrorMessage = errorMessage;
		ProcessedAt = DateTime.UtcNow;
	}
}
