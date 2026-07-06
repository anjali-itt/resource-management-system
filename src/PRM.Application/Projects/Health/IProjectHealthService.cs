using PRM.Contracts.Common;

namespace PRM.Application.Projects.Health;

public interface IProjectHealthService
{
    Task<Result> RecomputeAsync(int projectId, CancellationToken cancellationToken = default);
    Task<Result<int>> RecomputeAllAsync(CancellationToken cancellationToken = default);
}
