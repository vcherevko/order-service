using FluentAssertions;
using Order.Domain.ValueObjects;

namespace Order.Api.Tests.Domain;

public class OrderItemTests
{
	[Fact]
	public void OrderItem_ShouldBeCreated_WithValidData()
	{
		var productId = "product123";
		var quantity = 5;
		var unitPrice = 25.50m;

		var orderItem = new OrderItem(productId, quantity, unitPrice);

		orderItem.ProductId.Should().Be(productId);
		orderItem.Quantity.Should().Be(quantity);
		orderItem.UnitPrice.Should().Be(unitPrice);
		orderItem.TotalPrice.Should().Be(127.50m);
	}

	[Fact]
	public void OrderItem_ShouldThrowException_WhenProductIdIsEmpty()
	{
		var act = () => new OrderItem("", 1, 10.00m);

		act.Should().Throw<ArgumentException>()
			.WithMessage("*ProductId*");
	}

	[Fact]
	public void OrderItem_ShouldThrowException_WhenQuantityIsZero()
	{
		var act = () => new OrderItem("product1", 0, 10.00m);

		act.Should().Throw<ArgumentException>()
			.WithMessage("*must be greater than zero*");
	}

	[Fact]
	public void OrderItem_ShouldThrowException_WhenQuantityIsNegative()
	{
		var act = () => new OrderItem("product1", -5, 10.00m);

		act.Should().Throw<ArgumentException>()
			.WithMessage("*must be greater than zero*");
	}

	[Fact]
	public void OrderItem_ShouldThrowException_WhenUnitPriceIsNegative()
	{
		var act = () => new OrderItem("product1", 1, -10.00m);

		act.Should().Throw<ArgumentException>()
			.WithMessage("*cannot be negative*");
	}

	[Fact]
	public void OrderItem_ShouldAllowZeroUnitPrice()
	{
		var orderItem = new OrderItem("product1", 1, 0m);

		orderItem.UnitPrice.Should().Be(0m);
		orderItem.TotalPrice.Should().Be(0m);
	}
}
