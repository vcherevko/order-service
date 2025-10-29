using Microsoft.EntityFrameworkCore;
using Order.Application.Commands;
using Order.Application.DTOs;
using Order.Application.Handlers;
using Order.Application.Interfaces;
using Order.Infrastructure.BackgroundServices;
using Order.Infrastructure.Data;
using Order.Infrastructure.Messaging;
using Order.Infrastructure.Repositories;

namespace Order.Api;

public class Program
{
	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		var connectionString = builder.Configuration.GetConnectionString("PostgreSQL");
		builder.Services.AddDbContext<OrderDbContext>(options =>
			options.UseNpgsql(connectionString));

		builder.Services.AddScoped<IOrderRepository, OrderRepository>();
		builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
		builder.Services.AddScoped<CreateOrderCommandHandler>();
		builder.Services.AddScoped<ProcessOrderCommandHandler>();

		var rabbitMqHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
		var rabbitMqQueue = builder.Configuration["RabbitMQ:QueueName"] ?? "order-processing-queue";

		builder.Services.AddSingleton<IMessageQueue>(sp =>
		{
			var logger = sp.GetRequiredService<ILogger<RabbitMqMessageQueue>>();
			return new RabbitMqMessageQueue(rabbitMqHost, rabbitMqQueue, logger);
		});

		builder.Services.AddHostedService(sp =>
		{
			var logger = sp.GetRequiredService<ILogger<BackgroundOrderProcessor>>();
			return new BackgroundOrderProcessor(sp, logger, rabbitMqHost, rabbitMqQueue);
		});

		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen();

		var app = builder.Build();

		using (var scope = app.Services.CreateScope())
		{
			var dbContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
			dbContext.Database.EnsureCreated();
		}

		if (app.Environment.IsDevelopment())
		{
			app.UseSwagger();
			app.UseSwaggerUI();
		}

		// Workaround: demo purpose, redirect root path to Swagger UI
		app.MapGet("/", () => Results.Redirect("/swagger/index.html"))
			.WithName("Root")
			.WithOpenApi();

		app.MapPost("/api/orders", async (CreateOrderRequest request, CreateOrderCommandHandler handler) =>
			{
				try
				{
					var command = new CreateOrderCommand
					{
						CustomerId = request.CustomerId,
						Items = request.Items
					};

					var result = await handler.Handle(command, CancellationToken.None);

					return Results.Accepted($"/api/orders/{result.OrderId}", result);
				}
				catch (ArgumentException ex)
				{
					return Results.BadRequest(new { error = ex.Message });
				}
			})
			.WithName("CreateOrder")
			.WithOpenApi();

		app.MapGet("/api/orders/{id:guid}", async (Guid id, IOrderRepository repository) =>
			{
				var order = await repository.GetByIdAsync(id);

				if (order == null)
				{
					return Results.NotFound(new { error = $"Order {id} not found" });
				}

				var orderDto = new OrderDto
				{
					Id = order.Id,
					CustomerId = order.CustomerId,
					Items = order.Items.Select(i => new OrderItemDto
					{
						ProductId = i.ProductId,
						Quantity = i.Quantity,
						UnitPrice = i.UnitPrice
					}).ToList(),
					TotalAmount = order.TotalAmount,
					DiscountedAmount = order.DiscountedAmount,
					Status = order.Status.ToString(),
					ErrorMessage = order.ErrorMessage,
					CreatedAt = order.CreatedAt,
					ProcessedAt = order.ProcessedAt
				};

				return Results.Ok(orderDto);
			})
			.WithName("GetOrder")
			.WithOpenApi();

		app.Run();
	}
}
