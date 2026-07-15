using PRM.Contracts.Common;

namespace PRM.Contracts.Employees.Skills;

public interface IEmployeeSkillService
{
    Task<Result<IReadOnlyList<EmployeeSkillItem>>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
    Task<Result> AddAsync(int employeeId, AddSkillRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateProficiencyAsync(int employeeId, int skillId, UpdateProficiencyRequest request, CancellationToken cancellationToken = default);
    Task<Result> RemoveAsync(int employeeId, int skillId, CancellationToken cancellationToken = default);
}
