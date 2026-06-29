using PRM.Contracts.Common;

namespace PRM.Contracts.Projects.Milestones;

public interface IMilestoneService
{
    Task<Result<IReadOnlyList<MilestoneItem>>> ListForProjectAsync(int projectId, CancellationToken cancellationToken = default);
    Task<Result> AddAsync(int projectId, AddMilestoneRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateStatusAsync(int projectId, int milestoneId, UpdateMilestoneStatusRequest request, CancellationToken cancellationToken = default);
}
