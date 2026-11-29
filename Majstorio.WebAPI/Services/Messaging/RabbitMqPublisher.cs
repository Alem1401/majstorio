using System.Text;
using System.Text.Json;
using Majstorio.Model.Messages;
using RabbitMQ.Client;

namespace Majstorio.WebAPI.Services.Messaging;


public sealed class RabbitMqPublisher : IMessagePublisher, IAsyncDisposable
{
    public const string RoutingKey = "notification";
    // Must match the routing key the Worker's e-mail consumer listens on.
    private const string EmailRoutingKey = "email";

    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMqPublisher> _logger;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqPublisher(IConfiguration configuration, ILogger<RabbitMqPublisher> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public Task PublishAsync(NotificationMessage message) => SendAsync(RoutingKey, message);

    public Task PublishEmailAsync(EmailMessage message) => SendAsync(EmailRoutingKey, message);

    private async Task SendAsync<T>(string routingKey, T message)
    {
        // A channel must not be used by two requests at the same time.
        await _lock.WaitAsync();
        try
        {
            var channel = await GetChannelAsync();
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            var properties = new BasicProperties { Persistent = true, ContentType = "application/json" };
            await channel.BasicPublishAsync(Exchange, routingKey, false, properties, body);
        }
        catch (Exception exception)
        {
            // The business change is already saved, so a broker problem is logged instead of failing the request.
            // The message itself is not logged, because an e-mail contains a reset token.
            _logger.LogError(exception, "Could not publish a message with routing key {RoutingKey}.", routingKey);
        }
        finally
        {
            _lock.Release();
        }
    }

    private string Exchange => _configuration["RabbitMq:Exchange"]
        ?? throw new InvalidOperationException("RabbitMq__Exchange is not configured.");

    private async Task<IChannel> GetChannelAsync()
    {
        if (_channel is { IsOpen: true })
            return _channel;

        
        if (_connection != null)
            await _connection.DisposeAsync();

        _connection = await CreateFactory(_configuration).CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();
        await _channel.ExchangeDeclareAsync(Exchange, ExchangeType.Direct, durable: true);
        return _channel;
    }

    // Also used by NotificationRelay, so the API reads the connection settings in one place.
    public static ConnectionFactory CreateFactory(IConfiguration configuration) => new()
    {
        HostName = configuration["RabbitMq:Host"] ?? throw new InvalidOperationException("RabbitMq__Host is not configured."),
        Port = int.Parse(configuration["RabbitMq:Port"] ?? "5672"),
        UserName = configuration["RabbitMq:UserName"] ?? throw new InvalidOperationException("RabbitMq__UserName is not configured."),
        Password = configuration["RabbitMq:Password"] ?? throw new InvalidOperationException("RabbitMq__Password is not configured."),
        VirtualHost = configuration["RabbitMq:VirtualHost"] ?? "/"
    };

    public async ValueTask DisposeAsync()
    {
        if (_channel != null) await _channel.DisposeAsync();
        if (_connection != null) await _connection.DisposeAsync();
    }
}
