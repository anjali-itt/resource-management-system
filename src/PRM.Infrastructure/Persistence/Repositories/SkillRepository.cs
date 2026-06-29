using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Repositories;

internal sealed class SkillRepository : ISkillRepository
{
    private readonly AppDbContext _dbContext;

    public SkillRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<Skill?> FindByNameAsync(string name, CancellationToken cancellationToken = default)
        => _dbContext.Skills.FirstOrDefaultAsync(s => s.Name == name, cancellationToken);

    public async Task AddAsync(Skill skill, CancellationToken cancellationToken = default)
        => await _dbContext.Skills.AddAsync(skill, cancellationToken);
}
