using PRM.Contracts.Common;

namespace PRM.Application.Email;

public interface IEmailSender
{
    bool IsEnabled { get; }
    Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
