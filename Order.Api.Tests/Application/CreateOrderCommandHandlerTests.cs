using FluentAssertions;
using Moq;
using Order.Application.Commands;
using Order.Application.DTOs;
using Order.Application.Handlers;
using Order.Application.Interfaces;
using Order.Domain.Entities;

namespace Order.Api.Tests.Application;

public class CreateOrderCommandHandlerTests
{
	private readonly Mock<IOrderRepository> _orderRepositoryMock;
	private readonly Mock<IMessageQueue> _messageQueueMock;
	private readonly Mock<IUnitOfWork> _unitOfWorkMock;
	private readonly CreateOrderCommandHandler _handler;

	public CreateOrderCommandHandlerTests()
	{
		_orderRepositoryMock = new Mock<IOrderRepository>();
		_messageQueueMock = new Mock<IMessageQueue>();
		_unitOfWorkMock = new Mock<IUnitOfWork>();
		_handler = new CreateOrderCommandHandler(
			_orderRepositoryMock.Object,
			_messageQueueMock.Object,
			_unitOfWorkMock.Object);
	}

	[Fact]
	public async Task Handle_ShouldCreateOrder_WithValidCommand()
	{
		var command = new CreateOrderCommand
		{
			CustomerId = "customer123",
			Items = new List<OrderItemDto>
			{
				new() { ProductId = "product1", Quantity = 2, UnitPrice = 10.00m }
			}
		};

		var result = await _handler.Handle(command, CancellationToken.None);

		result.Should().NotBeNull();
		result.OrderId.Should().NotBeEmpty();
		result.Status.Should().Be("Pending");

		_orderRepositoryMock.Verify(
			x => x.AddAsync(It.IsAny<OrderEntity>(), It.IsAny<CancellationToken>()),
			Times.Once);
		_unitOfWorkMock.Verify(
			x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
			Times.Once);
		_messageQueueMock.Verify(
			x => x.PublishAsync(It.IsAny<ProcessOrderCommand>(), It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact]
	public async Task Handle_ShouldThrowException_WhenCustomerIdIsEmpty()
	{
		var command = new CreateOrderCommand
		{
			CustomerId = "",
			Items = new List<OrderItemDto>
			{
				new() { ProductId = "product1", Quantity = 1, UnitPrice = 10.00m }
			}
		};

		var act = async () => await _handler.Handle(command, CancellationToken.None);

		await act.Should().ThrowAsync<ArgumentException>();
	}

	[Fact]
	public async Task Handle_ShouldThrowException_WhenItemsAreEmpty()
	{
		var command = new CreateOrderCommand
		{
			CustomerId = "customer123",
			Items = new List<OrderItemDto>()
		};

		var act = async () => await _handler.Handle(command, CancellationToken.None);

		await act.Should().ThrowAsync<ArgumentException>();
	}

	[Fact]
	public async Task Handle_ShouldPublishOrderIdToQueue()
	{
		var command = new CreateOrderCommand
		{
			CustomerId = "customer123",
			Items = new List<OrderItemDto>
			{
				new() { ProductId = "product1", Quantity = 1, UnitPrice = 100.00m }
			}
		};

		var result = await _handler.Handle(command, CancellationToken.None);

		_messageQueueMock.Verify(
			x => x.PublishAsync(
				It.Is<ProcessOrderCommand>(cmd => cmd.OrderId == result.OrderId),
				It.IsAny<CancellationToken>()),
			Times.Once);
	}
}
