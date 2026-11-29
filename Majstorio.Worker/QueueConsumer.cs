using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Majstorio.Worker;

// The part every consumer shares: connect, read one queue, retry a failed message and reconnect.
// A consumer only says which queue it reads and what to do with a message.
public abstract class QueueConsumer : BackgroundService
{
    private const int MaxAttempts = 5;

    private readonly IConfiguration _configuration;
    private readonly ILogger _logger;

    protected QueueConsumer(IConfiguration configuration, ILogger logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    protected abstract string QueueName { get; }
    protected abstract string RoutingKey { get; }

    // The actual work for one message. An exception means "try again".
    protected abstract Task HandleAsync(byte[] body, IChannel channel, CancellationToken stoppingToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // If RabbitMQ is not up yet or the connection drops, log why and connect again,
        // so the worker never stops silently.
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ListenAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(exception, "RabbitMQ connection failed. Trying again in 5 seconds.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ListenAsync(CancellationToken stoppingToken)
    {
        var exchange = Setting("RabbitMq:Exchange");

        // 1. Connect to RabbitMQ with the values from .env.
        var factory = new ConnectionFactory
        {
            HostName = Setting("RabbitMq:Host"),
            Port = int.Parse(Setting("RabbitMq:Port")),
            UserName = Setting("RabbitMq:UserName"),
            Password = Setting("RabbitMq:Password"),
            VirtualHost = Setting("RabbitMq:VirtualHost")
        };
        await using var connection = await factory.CreateConnectionAsync(stoppingToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        // 2. Make sure the exchange and the queue exist, and connect them with the routing key.
        await channel.ExchangeDeclareAsync(exchange, ExchangeType.Direct, durable: true, cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: stoppingToken);
        await channel.QueueBindAsync(QueueName, exchange, RoutingKey, cancellationToken: stoppingToken);

        // 3. Run this code every time a message arrives.
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, delivery) =>
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    await HandleAsync(delivery.Body.ToArray(), channel, stoppingToken);
                    // Tell RabbitMQ the message is done, so it can delete it.
                    await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, stoppingToken);
                    return;
                }
                catch (Exception exception) when (attempt < MaxAttempts)
                {
                    // Retry with exponential backoff: 1 s, 2 s, 4 s, 8 s.
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));
                    _logger.LogWarning(exception, "Attempt {Attempt} failed. Retrying in {Delay}.", attempt, delay);
                    await Task.Delay(delay, stoppingToken);
                }
                catch (Exception exception)
                {
                    _logger.LogError(exception, "Message failed {Attempts} times and was dropped.", MaxAttempts);
                    await channel.BasicNackAsync(delivery.DeliveryTag, multiple: false, requeue: false, stoppingToken);
                    return;
                }
            }
        };
        await channel.BasicConsumeAsync(QueueName, autoAck: false, consumer: consumer, cancellationToken: stoppingToken);
        _logger.LogInformation("Listening on queue {Queue}.", QueueName);

        // Stay here while connected; when the connection drops, ExecuteAsync connects again.
        while (connection.IsOpen)
            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
    }

    protected string Setting(string key)
        => _configuration[key] ?? throw new InvalidOperationException($"{key.Replace(":", "__")} is not set in .env.");
}
