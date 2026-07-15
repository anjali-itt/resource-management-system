using PRM.Domain.Entities;

namespace PRM.Application.Abstractions.Persistence;

public interface ISystemConfigRepository
{
    Task<SystemConfiguration?> GetAsync(CancellationToken cancellationToken = default);
    Task AddAsync(SystemConfiguration config, CancellationToken cancellationToken = default);
    void Update(SystemConfiguration config);
}
