using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Repositories;

internal sealed class EmployeeSkillRepository : IEmployeeSkillRepository
{
    private readonly AppDbContext _dbContext;

    public EmployeeSkillRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public async Task<IReadOnlyList<EmployeeSkill>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default)
        => await _dbContext.EmployeeSkills
            .Include(es => es.Skill)
            .Where(es => es.EmployeeId == employeeId)
            .OrderBy(es => es.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<EmployeeSkill>> ListAllAsync(CancellationToken cancellationToken = default)
        => await _dbContext.EmployeeSkills
            .Include(es => es.Skill)
            .ToListAsync(cancellationToken);

    public Task<EmployeeSkill?> FindAsync(int employeeId, int skillId, CancellationToken cancellationToken = default)
        => _dbContext.EmployeeSkills
            .Include(es => es.Skill)
            .FirstOrDefaultAsync(es => es.EmployeeId == employeeId && es.SkillId == skillId, cancellationToken);

    public async Task AddAsync(EmployeeSkill employeeSkill, CancellationToken cancellationToken = default)
        => await _dbContext.EmployeeSkills.AddAsync(employeeSkill, cancellationToken);

    public void Update(EmployeeSkill employeeSkill) => _dbContext.EmployeeSkills.Update(employeeSkill);

    public void Remove(EmployeeSkill employeeSkill) => _dbContext.EmployeeSkills.Remove(employeeSkill);
}
