using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Repositories;

internal sealed class MilestoneRepository : IMilestoneRepository
{
    private readonly AppDbContext _dbContext;

    public MilestoneRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public async Task<IReadOnlyList<Milestone>> ListForProjectAsync(int projectId, CancellationToken cancellationToken = default)
        => await _dbContext.Milestones
            .Where(m => m.ProjectId == projectId)
            .OrderBy(m => m.DueDate)
            .ThenBy(m => m.Id)
            .ToListAsync(cancellationToken);

    public Task<Milestone?> FindAsync(int projectId, int milestoneId, CancellationToken cancellationToken = default)
        => _dbContext.Milestones
            .FirstOrDefaultAsync(m => m.Id == milestoneId && m.ProjectId == projectId, cancellationToken);

    public async Task AddAsync(Milestone milestone, CancellationToken cancellationToken = default)
        => await _dbContext.Milestones.AddAsync(milestone, cancellationToken);

    public void Update(Milestone milestone) => _dbContext.Milestones.Update(milestone);
}
