using PRM.Domain.Entities;

namespace PRM.Application.Email;

public interface IAtRiskEmailNotifier
{
    Task NotifyAsync(Project project, CancellationToken cancellationToken = default);
}
