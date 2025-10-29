using Order.Application.Commands;
using Order.Application.Interfaces;

namespace Order.Application.Handlers;

public class ProcessOrderCommandHandler
{
	private readonly IOrderRepository _orderRepository;
	private readonly IUnitOfWork _unitOfWork;

	public ProcessOrderCommandHandler(
		IOrderRepository orderRepository,
		IUnitOfWork unitOfWork)
	{
		_orderRepository = orderRepository;
		_unitOfWork = unitOfWork;
	}

	public async Task Handle(ProcessOrderCommand command, CancellationToken cancellationToken)
	{
		var order = await _orderRepository.GetByIdAsync(command.OrderId, cancellationToken);

		if (order == null)
		{
			throw new InvalidOperationException($"Order with ID {command.OrderId} not found.");
		}

		order.MarkAsProcessing();
		await _unitOfWork.SaveChangesAsync(cancellationToken);

		await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

		var random = new Random();
		var discountPercentage = random.Next(0, 11);
		order.ApplyDiscount(discountPercentage);

		order.MarkAsProcessed();
		await _orderRepository.UpdateAsync(order, cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
	}
}
