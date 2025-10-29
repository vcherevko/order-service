using Order.Application.Interfaces;

namespace Order.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
	private readonly OrderDbContext _context;

	public UnitOfWork(OrderDbContext context)
	{
		_context = context;
	}

	public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		await _context.SaveChangesAsync(cancellationToken);
	}
}
