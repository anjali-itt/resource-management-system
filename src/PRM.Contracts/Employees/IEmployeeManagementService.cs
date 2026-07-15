using PRM.Contracts.Common;

namespace PRM.Contracts.Employees;

public interface IEmployeeManagementService
{
    Task<Result<IReadOnlyList<EmployeeListItem>>> ListAsync(EmployeeFilter filter, CancellationToken cancellationToken = default);
    Task<Result<EmployeeDetail>> GetByIdAsync(int employeeId, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int employeeId, UpdateEmployeeRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeactivateAsync(int employeeId, CancellationToken cancellationToken = default);
    Task<Result> AssignManagerAsync(int employeeUserId, int managerUserId, CancellationToken cancellationToken = default);
    Task<Result> RestoreTimesheetAccessAsync(int employeeId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default);
}
