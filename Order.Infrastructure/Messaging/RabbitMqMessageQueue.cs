using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Order.Application.Interfaces;
using RabbitMQ.Client;

namespace Order.Infrastructure.Messaging;

public class RabbitMqMessageQueue : IMessageQueue, IDisposable
{
	private readonly IConnection _connection;
	private readonly IChannel _channel;
	private readonly string _queueName;
	private readonly ILogger<RabbitMqMessageQueue> _logger;

	public RabbitMqMessageQueue(string hostName, string queueName, ILogger<RabbitMqMessageQueue> logger)
	{
		_queueName = queueName;
		_logger = logger;

		var factory = new ConnectionFactory
		{
			HostName = hostName
		};

		try
		{
			_connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
			_channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

			_channel.QueueDeclareAsync(
				queue: _queueName,
				durable: true,
				exclusive: false,
				autoDelete: false,
				arguments: null).GetAwaiter().GetResult();

			_logger.LogInformation("RabbitMQ connection established to queue: {QueueName}", _queueName);
		}
		catch (Exception e)
		{
			_logger.LogError(e, "Failed to establish RabbitMQ connection to queue: {QueueName}", _queueName);
			throw;
		}
	}

	public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
	{
		var json = JsonSerializer.Serialize(message);
		var body = Encoding.UTF8.GetBytes(json);

		var properties = new BasicProperties
		{
			Persistent = true
		};

		try
		{
			await _channel.BasicPublishAsync(
				exchange: string.Empty,
				routingKey: _queueName,
				mandatory: false,
				basicProperties: properties,
				body: body,
				cancellationToken: cancellationToken);

			_logger.LogInformation("Published message to queue {QueueName}: {Message}", _queueName, json);
		}
		catch (Exception e)
		{
			_logger.LogError(e, "Failed to publish message to queue {QueueName}: {Message}", _queueName, json);
			throw;
		}
	}

	public void Dispose()
	{
		_channel?.Dispose();
		_connection?.Dispose();
	}
}
