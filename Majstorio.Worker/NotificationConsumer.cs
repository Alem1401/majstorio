using System.Text;
using System.Text.Json;
using Majstorio.Model.Messages;
using Majstorio.Services.Database;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

namespace Majstorio.Worker;

public sealed class NotificationConsumer : QueueConsumer
{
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

    protected override string RoutingKey => "notification";

    protected override async Task HandleAsync(byte[] body, IChannel channel, CancellationToken stoppingToken)
    {
        var userId = await SaveNotificationAsync(body);
        await channel.BasicPublishAsync(Setting("RabbitMq:Exchange"), CreatedRoutingKey,
            Encoding.UTF8.GetBytes(userId.ToString()), stoppingToken);
    }

    private async Task<int> SaveNotificationAsync(byte[] body)
    {
        var message = JsonSerializer.Deserialize<NotificationMessage>(body)
            ?? throw new InvalidOperationException("The message is empty.");

        using var scope = _scopeFactory.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<MajstorioDbContext>();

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
