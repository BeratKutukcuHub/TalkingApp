using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Notification.Application.Interfaces;
using TalkingAppMvp.APP.Notification.Domain.Exceptions;
using TalkingAppMvp.APP.Notification.Infrastructure.Configuration;

namespace TalkingAppMvp.APP.Notification.Infrastructure.Services;

public class SmtpEmailService : IEmailService
{
    private readonly SmtpSettings _settings;
    private readonly ILogSerilog<SmtpEmailService> _logger;

    public SmtpEmailService(IOptions<SmtpSettings> settings, ILogSerilog<SmtpEmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(
        string recipientEmail,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                EnableSsl = _settings.EnableSsl,
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                Timeout = _settings.TimeoutSeconds * 1000
            };

            var message = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            message.To.Add(recipientEmail);

            await client.SendMailAsync(message, cancellationToken);

            var logSource = new LogSource(nameof(SmtpEmailService), nameof(SendEmailAsync));
        }
        catch (SmtpException ex)
        {
            var logSource = new LogSource(nameof(SmtpEmailService), nameof(SendEmailAsync));
            _logger.Error("SMTP error while sending email to {RecipientEmail}", ex, logSource, recipientEmail);
            throw new SmtpConnectionException(nameof(SmtpEmailService), nameof(SendEmailAsync), ex.Message);
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(SmtpEmailService), nameof(SendEmailAsync));
            _logger.Error("Unexpected error while sending email to {RecipientEmail}", ex, logSource, recipientEmail);
            throw;
        }
    }
}
