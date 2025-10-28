namespace Order.Api;

public class Program
{
	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen();

		var app = builder.Build();

		// Configure the HTTP request pipeline.
		if (app.Environment.IsDevelopment())
		{
			app.UseSwagger();
			app.UseSwaggerUI();
		}

		app.UseHttpsRedirection();

		app.MapPost("/order", () =>
			{
				return Results.Created("/order/123", new { OrderId = 123, Status = "Created" });
			})
			.WithOpenApi();

		app.MapGet("/orders/{customerId}", (long customerId) =>
			{
				return new[]
				{
					new { OrderId = 1, CustomerId = customerId, Amount = 99.99 },
					new { OrderId = 2, CustomerId = customerId, Amount = 149.49 }
				};
			})
			.WithOpenApi();

		app.Run();
	}
}
