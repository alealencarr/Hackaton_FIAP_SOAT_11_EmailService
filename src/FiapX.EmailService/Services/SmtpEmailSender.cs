using System.Net;
using System.Net.Mail;

namespace FiapX.EmailService.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly ILogger<SmtpEmailSender> _logger;
    private readonly bool _enabled;
    private readonly IConfiguration _config;

    public SmtpEmailSender(IConfiguration config, ILogger<SmtpEmailSender> logger)
    {
        _config = config;
        _logger = logger;
        _enabled = bool.Parse(config["Email:Enabled"] ?? "false");
    }

    public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
    {
        if (_config["Email:Enabled"]?.ToLower() != "true")
        {
            _logger.LogInformation("Email disabled, skipping send.");
            return; // ?? aqui você não chama o SmtpClient
        }

        using var client = new SmtpClient(_config["Email:SmtpHost"], int.Parse(_config["Email:SmtpPort"] ?? "587"));
        client.Credentials = new NetworkCredential(_config["Email:SmtpUser"], _config["Email:SmtpPassword"]);
        client.EnableSsl = true;
        await client.SendMailAsync(new MailMessage(_config["Email:FromEmail"]!, to, subject, body) { IsBodyHtml = isHtml });
    }
}
