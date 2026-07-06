using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Repositories;

internal sealed class SystemConfigRepository : ISystemConfigRepository
{
    private readonly AppDbContext _dbContext;

    public SystemConfigRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<SystemConfiguration?> GetAsync(CancellationToken cancellationToken = default)
        => _dbContext.SystemConfig.FirstOrDefaultAsync(c => c.Id == SystemConfiguration.SingletonId, cancellationToken);

    public async Task AddAsync(SystemConfiguration config, CancellationToken cancellationToken = default)
        => await _dbContext.SystemConfig.AddAsync(config, cancellationToken);

    public void Update(SystemConfiguration config) => _dbContext.SystemConfig.Update(config);
}
