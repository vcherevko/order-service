using FluentAssertions;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.ValueObjects;

namespace Order.Api.Tests.Domain;

public class OrderTests
{
	[Fact]
	public void Order_ShouldBeCreated_WithValidData()
	{
		var customerId = "customer123";
		var items = new List<OrderItem>
		{
			new("product1", 2, 10.00m),
			new("product2", 1, 15.00m)
		};

		var order = new OrderEntity(customerId, items);

		order.CustomerId.Should().Be(customerId);
		order.Items.Should().HaveCount(2);
		order.TotalAmount.Should().Be(35.00m);
		order.DiscountedAmount.Should().BeNull();
		order.Status.Should().Be(OrderStatus.Pending);
		order.ErrorMessage.Should().BeNull();
		order.Id.Should().NotBeEmpty();
		order.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
		order.ProcessedAt.Should().BeNull();
	}

	[Fact]
	public void Order_ShouldThrowException_WhenCustomerIdIsEmpty()
	{
		var items = new List<OrderItem> { new("product1", 1, 10.00m) };

		var act = () => new OrderEntity("", items);

		act.Should().Throw<ArgumentException>()
			.WithMessage("*CustomerId*");
	}

	[Fact]
	public void Order_ShouldThrowException_WhenItemsAreEmpty()
	{
		var act = () => new OrderEntity("customer123", new List<OrderItem>());

		act.Should().Throw<ArgumentException>()
			.WithMessage("*at least one item*");
	}

	[Fact]
	public void ApplyDiscount_ShouldCalculateCorrectAmount()
	{
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});

		order.ApplyDiscount(10);

		order.DiscountedAmount.Should().Be(90.00m);
	}

	[Fact]
	public void ApplyDiscount_ShouldThrowException_WhenDiscountIsNegative()
	{
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});

		var act = () => order.ApplyDiscount(-5);

		act.Should().Throw<ArgumentException>();
	}

	[Fact]
	public void ApplyDiscount_ShouldThrowException_WhenDiscountIsOver100()
	{
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});

		var act = () => order.ApplyDiscount(150);

		act.Should().Throw<ArgumentException>();
	}

	[Fact]
	public void MarkAsProcessing_ShouldUpdateStatus()
	{
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});

		order.MarkAsProcessing();

		order.Status.Should().Be(OrderStatus.Processing);
	}

	[Fact]
	public void MarkAsProcessed_ShouldUpdateStatusAndProcessedAt()
	{
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});

		order.MarkAsProcessed();

		order.Status.Should().Be(OrderStatus.Processed);
		order.ProcessedAt.Should().NotBeNull();
		order.ProcessedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
	}

	[Fact]
	public void MarkAsFailed_ShouldUpdateStatusAndSetErrorMessage()
	{
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});
		var errorMessage = "Processing failed";

		order.MarkAsFailed(errorMessage);

		order.Status.Should().Be(OrderStatus.Failed);
		order.ErrorMessage.Should().Be(errorMessage);
		order.ProcessedAt.Should().NotBeNull();
	}

	[Fact]
	public void MarkAsFailed_ShouldThrowException_WhenErrorMessageIsEmpty()
	{
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});

		var act = () => order.MarkAsFailed("");

		act.Should().Throw<ArgumentException>();
	}
}
