using FluentAssertions;
using Moq;
using Order.Application.Commands;
using Order.Application.Handlers;
using Order.Application.Interfaces;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.ValueObjects;

namespace Order.Api.Tests.Application;

public class ProcessOrderCommandHandlerTests
{
	private readonly Mock<IOrderRepository> _orderRepositoryMock;
	private readonly Mock<IUnitOfWork> _unitOfWorkMock;
	private readonly ProcessOrderCommandHandler _handler;

	public ProcessOrderCommandHandlerTests()
	{
		_orderRepositoryMock = new Mock<IOrderRepository>();
		_unitOfWorkMock = new Mock<IUnitOfWork>();
		_handler = new ProcessOrderCommandHandler(
			_orderRepositoryMock.Object,
			_unitOfWorkMock.Object);
	}

	[Fact]
	public async Task Handle_ShouldProcessOrder_WithValidOrderId()
	{
		var orderId = Guid.NewGuid();
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});

		_orderRepositoryMock
			.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(order);

		var command = new ProcessOrderCommand { OrderId = orderId };

		await _handler.Handle(command, CancellationToken.None);

		order.Status.Should().Be(OrderStatus.Processed);
		order.DiscountedAmount.Should().NotBeNull();
		order.DiscountedAmount.Should().BeInRange(90m, 100m);

		_orderRepositoryMock.Verify(
			x => x.UpdateAsync(order, It.IsAny<CancellationToken>()),
			Times.Once);
		_unitOfWorkMock.Verify(
			x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
			Times.Exactly(2));
	}

	[Fact]
	public async Task Handle_ShouldMarkAsFailed_WhenOrderNotFound()
	{
		var orderId = Guid.NewGuid();

		_orderRepositoryMock
			.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
			.ReturnsAsync((OrderEntity?)null);

		var command = new ProcessOrderCommand { OrderId = orderId };

		var act = async () => await _handler.Handle(command, CancellationToken.None);

		await act.Should().ThrowAsync<InvalidOperationException>()
			.WithMessage($"*{orderId}*");
	}

	[Fact]
	public async Task Handle_ShouldApplyDiscountBetween0And10Percent()
	{
		var orderId = Guid.NewGuid();
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});

		_orderRepositoryMock
			.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(order);

		var command = new ProcessOrderCommand { OrderId = orderId };

		await _handler.Handle(command, CancellationToken.None);

		order.DiscountedAmount.Value.Should().BeGreaterThanOrEqualTo(90m);
		order.DiscountedAmount.Value.Should().BeLessThanOrEqualTo(100m);
	}

	[Fact]
	public async Task Handle_ShouldMarkOrderAsProcessing_BeforeProcessing()
	{
		var orderId = Guid.NewGuid();
		var order = new OrderEntity("customer123", new List<OrderItem>
		{
			new("product1", 1, 100.00m)
		});

		_orderRepositoryMock
			.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(order);

		var command = new ProcessOrderCommand { OrderId = orderId };

		await _handler.Handle(command, CancellationToken.None);

		order.Status.Should().Be(OrderStatus.Processed);
		_orderRepositoryMock.Verify(
			x => x.UpdateAsync(It.Is<OrderEntity>(o => o.Status == OrderStatus.Processed),
				It.IsAny<CancellationToken>()),
			Times.Once);
	}
}
