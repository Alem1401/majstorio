using System.Text;
using System.Text.Json;
using Majstorio.Model.Messages;
using Majstorio.Services.Database;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

namespace Majstorio.Worker;

// Listens on the notifications queue and turns every message into a Notification row.
public sealed class NotificationConsumer : QueueConsumer
{
    // The API listens for this one and tells the phone of that user.
    private const string CreatedRoutingKey = "notification.created";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationConsumer> _logger;

    public NotificationConsumer(IConfiguration configuration, IServiceScopeFactory scopeFactory,
        ILogger<NotificationConsumer> logger) : base(configuration, logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override string QueueName => Setting("RabbitMq:Queue");

    // Must match the routing key the API publishes with.
    protected override string RoutingKey => "notification";

    protected override async Task HandleAsync(byte[] body, IChannel channel, CancellationToken stoppingToken)
    {
        var userId = await SaveNotificationAsync(body);
        // Tell the API who has a new notification; the body is only the user id.
        await channel.BasicPublishAsync(Setting("RabbitMq:Exchange"), CreatedRoutingKey,
            Encoding.UTF8.GetBytes(userId.ToString()), stoppingToken);
    }

    // The actual work: one Notification row per message.
    private async Task<int> SaveNotificationAsync(byte[] body)
    {
        var message = JsonSerializer.Deserialize<NotificationMessage>(body)
            ?? throw new InvalidOperationException("The message is empty.");

        // The DbContext is scoped, so each message gets its own.
        using var scope = _scopeFactory.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<MajstorioDbContext>();

        // A message delivered again (the worker stopped before its ack) was already saved.
        if (await ctx.Notifications.AnyAsync(notification => notification.EventId == message.EventId))
            return message.UserId;

        ctx.Notifications.Add(new Notification
        {
            EventId = message.EventId,
            UserId = message.UserId,
            ServiceRequestId = message.ServiceRequestId,
            Title = message.Title,
            Message = message.Message
        });
        await ctx.SaveChangesAsync();
        _logger.LogInformation("Created notification for user {UserId}.", message.UserId);
        return message.UserId;
    }
}
