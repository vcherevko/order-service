using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Order.Application.Commands;
using Order.Application.Handlers;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Order.Infrastructure.BackgroundServices;

public class BackgroundOrderProcessor : BackgroundService
{
	private readonly IServiceProvider _serviceProvider;
	private readonly ILogger<BackgroundOrderProcessor> _logger;
	private readonly string _hostName;
	private readonly string _queueName;
	private IConnection? _connection;
	private IChannel? _channel;
	private int _processedOrderCount = 0;

	public BackgroundOrderProcessor(
		IServiceProvider serviceProvider,
		ILogger<BackgroundOrderProcessor> logger,
		string hostName,
		string queueName)
	{
		_serviceProvider = serviceProvider;
		_logger = logger;
		_hostName = hostName;
		_queueName = queueName;
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

		var factory = new ConnectionFactory
		{
			HostName = _hostName
		};

		_connection = await factory.CreateConnectionAsync(stoppingToken);
		_channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

		await _channel.QueueDeclareAsync(
			queue: _queueName,
			durable: true,
			exclusive: false,
			autoDelete: false,
			arguments: null,
			cancellationToken: stoppingToken);

		var consumer = new AsyncEventingBasicConsumer(_channel);
		consumer.ReceivedAsync += async (model, ea) =>
		{
			try
			{
				var body = ea.Body.ToArray();
				var json = Encoding.UTF8.GetString(body);
				var command = JsonSerializer.Deserialize<ProcessOrderCommand>(json);

				if (command != null)
				{
					_logger.LogInformation("Processing order: {OrderId}", command.OrderId);

					using var scope = _serviceProvider.CreateScope();
					var handler = scope.ServiceProvider.GetRequiredService<ProcessOrderCommandHandler>();

					await handler.Handle(command, stoppingToken);

					_processedOrderCount++;
					_logger.LogInformation("Processed orders count: {Count}", _processedOrderCount);

					await _channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error processing order");
				await _channel.BasicNackAsync(ea.DeliveryTag, false, false, stoppingToken);
			}
		};

		await _channel.BasicConsumeAsync(
			queue: _queueName,
			autoAck: false,
			consumer: consumer,
			cancellationToken: stoppingToken);

		_logger.LogInformation("Background order processor started");

		await Task.Delay(Timeout.Infinite, stoppingToken);
	}

	public override void Dispose()
	{
		_channel?.Dispose();
		_connection?.Dispose();
		base.Dispose();
	}
}
