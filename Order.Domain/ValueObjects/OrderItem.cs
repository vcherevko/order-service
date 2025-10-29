namespace Order.Domain.ValueObjects;

public class OrderItem
{
	public string ProductId { get; private set; }
	public int Quantity { get; private set; }
	public decimal UnitPrice { get; private set; }
	public decimal TotalPrice => Quantity * UnitPrice;

	public OrderItem(string productId, int quantity, decimal unitPrice)
	{
		if (string.IsNullOrWhiteSpace(productId))
		{
			throw new ArgumentException("ProductId cannot be empty.", nameof(productId));
		}

		if (quantity <= 0)
		{
			throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
		}

		if (unitPrice < 0)
		{
			throw new ArgumentException("UnitPrice cannot be negative.", nameof(unitPrice));
		}

		ProductId = productId;
		Quantity = quantity;
		UnitPrice = unitPrice;
	}
}