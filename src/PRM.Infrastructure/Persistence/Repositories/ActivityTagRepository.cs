using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Repositories;

internal sealed class ActivityTagRepository : IActivityTagRepository
{
    private readonly AppDbContext _dbContext;

    public ActivityTagRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public async Task<IReadOnlyList<ActivityTag>> ListAsync(CancellationToken cancellationToken = default)
        => await _dbContext.ActivityTags.OrderBy(t => t.Id).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<int>> ListIdsAsync(CancellationToken cancellationToken = default)
        => await _dbContext.ActivityTags.Select(t => t.Id).ToListAsync(cancellationToken);
}
