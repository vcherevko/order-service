using Microsoft.EntityFrameworkCore;
using Order.Application.Interfaces;
using Order.Domain.Entities;
using Order.Infrastructure.Data;

namespace Order.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
	private readonly OrderDbContext _context;

	public OrderRepository(OrderDbContext context)
	{
		_context = context;
	}

	public async Task<OrderEntity?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
	{
		return await _context.Orders
			.Include(o => o.Items)
			.FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
	}

	public async Task AddAsync(OrderEntity order, CancellationToken cancellationToken = default)
	{
		await _context.Orders.AddAsync(order, cancellationToken);
	}

	public Task UpdateAsync(OrderEntity order, CancellationToken cancellationToken = default)
	{
		_context.Orders.Update(order);
		return Task.CompletedTask;
	}
}
