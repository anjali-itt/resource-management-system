using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Repositories;

internal sealed class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _dbContext;

    public ProjectRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _dbContext.Projects
            .Include(p => p.Manager)
            .Include(p => p.Milestones)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Project>> ListAllAsync(CancellationToken cancellationToken = default)
        => await _dbContext.Projects
            .Include(p => p.Manager)
            .Include(p => p.Milestones)
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Project>> ListByManagerAsync(int managerUserId, CancellationToken cancellationToken = default)
        => await _dbContext.Projects
            .Include(p => p.Manager)
            .Include(p => p.Milestones)
            .Where(p => p.ManagerUserId == managerUserId)
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
        => await _dbContext.Projects.AddAsync(project, cancellationToken);

    public void Update(Project project) => _dbContext.Projects.Update(project);
}
