using Microsoft.Extensions.Logging;
using PRM.Application.Email;
using PRM.Contracts.Common;

namespace PRM.Infrastructure.Email;

internal sealed class NullEmailSender : IEmailSender
{
    private readonly ILogger<NullEmailSender> _logger;

    public NullEmailSender(ILogger<NullEmailSender> logger) => _logger = logger;

    public bool IsEnabled => false;

    public Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Email disabled. Would have sent to {To} with subject '{Subject}'.",
            message.ToAddress,
            message.Subject);
        return Task.FromResult(Result.Success());
    }
}
