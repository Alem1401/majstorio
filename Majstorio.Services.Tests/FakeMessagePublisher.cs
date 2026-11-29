using Majstorio.Model.Messages;

namespace Majstorio.Services.Tests;

public class FakeMessagePublisher : IMessagePublisher
{
    public List<NotificationMessage> Sent { get; } = [];

    public List<EmailMessage> Emails { get; } = [];

    public Task PublishEmailAsync(EmailMessage message)
    {
        Emails.Add(message);
        return Task.CompletedTask;
    }

    public Task PublishAsync(NotificationMessage message)
    {
        Sent.Add(message);
        return Task.CompletedTask;
    }
}
