using FiapX.EmailService.Models;
using FiapX.EmailService.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace FiapX.EmailService;

public class EmailConsumerWorker : BackgroundService
{
    private readonly ILogger<EmailConsumerWorker> _logger;
    private readonly IEmailSender _emailSender;
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public EmailConsumerWorker(ILogger<EmailConsumerWorker> logger, IEmailSender emailSender, IConfiguration config)
    {
        _logger = logger;
        _emailSender = emailSender;
        var factory = new ConnectionFactory
        {
            HostName = config["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(config["RabbitMQ:Port"] ?? "5672"),
            UserName = config["RabbitMQ:UserName"] ?? "guest",
            Password = config["RabbitMQ:Password"] ?? "guest"
        };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.QueueDeclare("email-queue", true, false, false);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (_, ea) =>
        {
            var message = Encoding.UTF8.GetString(ea.Body.ToArray());
            var email = JsonSerializer.Deserialize<EmailMessage>(message, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (email != null)
            {
                await _emailSender.SendEmailAsync(email.To, email.Subject, email.Body, email.IsHtml);
                _channel.BasicAck(ea.DeliveryTag, false);
            }
        };
        _channel.BasicConsume("email-queue", false, consumer);
        return Task.CompletedTask;
    }
}
