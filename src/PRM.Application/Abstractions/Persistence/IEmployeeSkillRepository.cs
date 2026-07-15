using PRM.Domain.Entities;

namespace PRM.Application.Abstractions.Persistence;

public interface IEmployeeSkillRepository
{
    Task<IReadOnlyList<EmployeeSkill>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmployeeSkill>> ListAllAsync(CancellationToken cancellationToken = default);
    Task<EmployeeSkill?> FindAsync(int employeeId, int skillId, CancellationToken cancellationToken = default);
    Task AddAsync(EmployeeSkill employeeSkill, CancellationToken cancellationToken = default);
    void Update(EmployeeSkill employeeSkill);
    void Remove(EmployeeSkill employeeSkill);
}
