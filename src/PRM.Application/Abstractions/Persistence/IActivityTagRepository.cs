using PRM.Domain.Entities;

namespace PRM.Application.Abstractions.Persistence;

public interface IActivityTagRepository
{
    Task<IReadOnlyList<ActivityTag>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<int>> ListIdsAsync(CancellationToken cancellationToken = default);
}
