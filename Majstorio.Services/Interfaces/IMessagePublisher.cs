using Majstorio.Model.Messages;

public interface IMessagePublisher
{
    Task PublishAsync(NotificationMessage message);
    Task PublishEmailAsync(EmailMessage message);
}
