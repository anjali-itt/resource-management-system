using PRM.Domain.Entities;

namespace PRM.Application.Abstractions.Persistence;

public interface IMilestoneRepository
{
    Task<IReadOnlyList<Milestone>> ListForProjectAsync(int projectId, CancellationToken cancellationToken = default);
    Task<Milestone?> FindAsync(int projectId, int milestoneId, CancellationToken cancellationToken = default);
    Task AddAsync(Milestone milestone, CancellationToken cancellationToken = default);
    void Update(Milestone milestone);
}
