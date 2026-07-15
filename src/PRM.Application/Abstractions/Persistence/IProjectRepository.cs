using PRM.Domain.Entities;

namespace PRM.Application.Abstractions.Persistence;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Project>> ListAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Project>> ListByManagerAsync(int managerUserId, CancellationToken cancellationToken = default);
    Task AddAsync(Project project, CancellationToken cancellationToken = default);
    void Update(Project project);
}
