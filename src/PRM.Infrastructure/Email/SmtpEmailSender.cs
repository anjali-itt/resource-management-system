using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PRM.Application.Email;
using PRM.Contracts.Common;

namespace PRM.Infrastructure.Email;

internal sealed class SmtpEmailSender : IEmailSender
{
    private static readonly SemaphoreSlim SendGate = new(1, 1);
    private static DateTime _lastSentUtc = DateTime.MinValue;

    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<EmailSettings> settings, ILogger<SmtpEmailSender> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public bool IsEnabled => true;

    public async Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        await SendGate.WaitAsync(cancellationToken);
        try
        {
            var minInterval = TimeSpan.FromMilliseconds(Math.Max(0, _settings.MinIntervalMs));
            var elapsed = DateTime.UtcNow - _lastSentUtc;
            if (elapsed < minInterval)
                await Task.Delay(minInterval - elapsed, cancellationToken);

            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = _settings.EnableSsl,
            };

            using var mail = new MailMessage
            {
                From = new MailAddress(_settings.FromAddress, _settings.FromName),
                Subject = message.Subject,
                Body = message.Body,
                IsBodyHtml = false,
            };
            mail.To.Add(message.ToAddress);

            await client.SendMailAsync(mail, cancellationToken);
            _lastSentUtc = DateTime.UtcNow;
            _logger.LogInformation("Email sent to {To}: {Subject}", message.ToAddress, message.Subject);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _lastSentUtc = DateTime.UtcNow;
            _logger.LogError(ex, "Failed to send email to {To}", message.ToAddress);
            return Result.Failure($"Email send failed: {ex.Message}");
        }
        finally
        {
            SendGate.Release();
        }
    }
}
