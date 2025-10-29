using Microsoft.EntityFrameworkCore;
using Order.Domain.Entities;

namespace Order.Infrastructure.Data;

public class OrderDbContext : DbContext
{
	public DbSet<OrderEntity> Orders { get; set; } = null!;

	public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<OrderEntity>(entity =>
		{
			entity.ToTable("Orders");
			entity.HasKey(e => e.Id);

			entity.Property(e => e.CustomerId)
				.IsRequired()
				.HasMaxLength(100);

			entity.Property(e => e.TotalAmount)
				.HasPrecision(18, 2);

			entity.Property(e => e.DiscountedAmount)
				.HasPrecision(18, 2);

			entity.Property(e => e.Status)
				.IsRequired()
				.HasConversion<string>();

			entity.Property(e => e.ErrorMessage)
				.HasMaxLength(500);

			entity.Property(e => e.CreatedAt)
				.IsRequired();

			entity.OwnsMany(e => e.Items, items =>
			{
				items.ToTable("OrderItems");
				items.WithOwner().HasForeignKey("OrderId");
				items.Property<int>("Id").ValueGeneratedOnAdd();
				items.HasKey("Id");

				items.Property(i => i.ProductId)
					.IsRequired()
					.HasMaxLength(100);

				items.Property(i => i.Quantity)
					.IsRequired();

				items.Property(i => i.UnitPrice)
					.HasPrecision(18, 2);
			});
		});
	}
}