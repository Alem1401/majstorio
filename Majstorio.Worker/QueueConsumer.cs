using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Majstorio.Worker;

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

    protected abstract Task HandleAsync(byte[] body, IChannel channel, CancellationToken stoppingToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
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

        await channel.ExchangeDeclareAsync(exchange, ExchangeType.Direct, durable: true, cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: stoppingToken);
        await channel.QueueBindAsync(QueueName, exchange, RoutingKey, cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, delivery) =>
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    await HandleAsync(delivery.Body.ToArray(), channel, stoppingToken);
                    await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, stoppingToken);
                    return;
                }
                catch (Exception exception) when (attempt < MaxAttempts)
                {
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

        while (connection.IsOpen)
            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
    }

    protected string Setting(string key)
        => _configuration[key] ?? throw new InvalidOperationException($"{key.Replace(":", "__")} is not set in .env.");
}
