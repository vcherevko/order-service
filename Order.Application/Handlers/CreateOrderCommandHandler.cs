using Order.Application.Commands;
using Order.Application.DTOs;
using Order.Application.Interfaces;
using Order.Domain.Entities;
using Order.Domain.ValueObjects;

namespace Order.Application.Handlers;

public class CreateOrderCommandHandler
{
	private readonly IOrderRepository _orderRepository;
	private readonly IMessageQueue _messageQueue;
	private readonly IUnitOfWork _unitOfWork;

	public CreateOrderCommandHandler(
		IOrderRepository orderRepository,
		IMessageQueue messageQueue,
		IUnitOfWork unitOfWork)
	{
		_orderRepository = orderRepository;
		_messageQueue = messageQueue;
		_unitOfWork = unitOfWork;
	}

	public async Task<CreateOrderResponse> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
	{
		var items = command.Items
			.Select(dto => new OrderItem(dto.ProductId, dto.Quantity, dto.UnitPrice))
			.ToList();

		var order = new OrderEntity(command.CustomerId, items);

		await _orderRepository.AddAsync(order, cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);

		await _messageQueue.PublishAsync(new ProcessOrderCommand { OrderId = order.Id }, cancellationToken);

		return new CreateOrderResponse
		{
			OrderId = order.Id,
			Status = order.Status.ToString()
		};
	}
}
