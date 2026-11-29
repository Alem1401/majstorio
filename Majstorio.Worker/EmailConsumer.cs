using System.Net;
using System.Net.Mail;
using System.Text.Json;
using Majstorio.Model.Messages;
using RabbitMQ.Client;

namespace Majstorio.Worker;

// Listens on the e-mail queue and sends every message through the SMTP server from .env.
public sealed class EmailConsumer : QueueConsumer
{
    private readonly ILogger<EmailConsumer> _logger;
    private readonly string _host;
    private readonly int _port;
    private readonly bool _useSsl;
    private readonly string _userName;
    private readonly string _password;
    private readonly string _from;

    public EmailConsumer(IConfiguration configuration, ILogger<EmailConsumer> logger) : base(configuration, logger)
    {
        _logger = logger;
        _host = Setting("Smtp:Host");
        _port = int.Parse(Setting("Smtp:Port"));
        _useSsl = bool.Parse(Setting("Smtp:UseSsl"));
        _userName = Setting("Smtp:UserName");
        _password = Setting("Smtp:Password");
        _from = Setting("Smtp:From");
    }

    protected override string QueueName => Setting("RabbitMq:EmailQueue");

    // Must match the routing key the API publishes with.
    protected override string RoutingKey => "email";

    protected override async Task HandleAsync(byte[] body, IChannel channel, CancellationToken stoppingToken)
    {
        var message = JsonSerializer.Deserialize<EmailMessage>(body)
            ?? throw new InvalidOperationException("The message is empty.");

        using var client = new SmtpClient(_host, _port)
        {
            EnableSsl = _useSsl,
            Credentials = new NetworkCredential(_userName, _password)
        };
        using var mail = new MailMessage(_from, message.ToEmail, message.Subject, message.Body);
        await client.SendMailAsync(mail, stoppingToken);

        _logger.LogInformation("E-mail \"{Subject}\" was sent.", message.Subject);
    }
}
