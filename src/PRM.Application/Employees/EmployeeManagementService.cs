using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Common;
using PRM.Contracts.Employees;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Employees;

public sealed class EmployeeManagementService : IEmployeeManagementService
{
    private readonly IEmployeeRepository _employees;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeManagementService(
        IEmployeeRepository employees,
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _employees = employees;
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<EmployeeListItem>>> ListAsync(
        EmployeeFilter filter,
        CancellationToken cancellationToken = default)
    {
        var employees = await _employees.ListAllAsync(cancellationToken);

        var query = employees.AsEnumerable();
        if (filter.Status is not null)
            query = query.Where(e => e.Status == filter.Status);
        if (!string.IsNullOrWhiteSpace(filter.Department))
            query = query.Where(e => string.Equals(e.Department, filter.Department, StringComparison.OrdinalIgnoreCase));

        var items = query
            .Select(e => new EmployeeListItem(
                e.Id,
                e.UserId,
                e.User?.FullName ?? string.Empty,
                e.Department,
                e.Status,
                e.IsActive))
            .ToList();

        return Result<IReadOnlyList<EmployeeListItem>>.Success(items);
    }

    public async Task<Result<EmployeeDetail>> GetByIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken);
        if (employee is null)
            return Result<EmployeeDetail>.Failure($"Employee {employeeId} not found.");

        string? managerName = null;
        if (employee.ManagerUserId is int managerId)
        {
            var manager = await _users.GetByIdAsync(managerId, cancellationToken);
            managerName = manager?.FullName;
        }

        var detail = new EmployeeDetail(
            employee.Id,
            employee.UserId,
            employee.User?.Username ?? string.Empty,
            employee.User?.FullName ?? string.Empty,
            employee.User?.Email ?? string.Empty,
            employee.Department,
            employee.Designation,
            employee.Status,
            employee.IsActive,
            employee.ManagerUserId,
            managerName);

        return Result<EmployeeDetail>.Success(detail);
    }

    public async Task<Result> UpdateAsync(
        int employeeId,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken);
        if (employee is null)
            return Result.Failure($"Employee {employeeId} not found.");

        employee.Department = (request.Department ?? string.Empty).Trim();
        employee.Designation = (request.Designation ?? string.Empty).Trim();
        employee.UpdatedAt = DateTime.UtcNow;

        _employees.Update(employee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeactivateAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken);
        if (employee is null)
            return Result.Failure($"Employee {employeeId} not found.");

        if (!employee.IsActive)
            return Result.Failure("Employee is already inactive.");

        var linkedUser = await _users.GetByIdAsync(employee.UserId, cancellationToken);
        if (linkedUser is null)
            return Result.Failure("Linked user account not found.");

        var now = DateTime.UtcNow;

        employee.IsActive = false;
        employee.UpdatedAt = now;
        _employees.Update(employee);

        linkedUser.IsActive = false;
        linkedUser.UpdatedAt = now;
        _users.Update(linkedUser);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreTimesheetAccessAsync(
        int employeeId,
        int requestingUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken);
        if (employee is null)
            return Result.Failure($"Employee {employeeId} not found.");

        if (!isAdmin && employee.ManagerUserId != requestingUserId)
            return Result.Failure("Only the reporting manager can restore access for this employee.");

        if (!employee.TimesheetSubmissionFrozen)
            return Result.Failure("This employee's timesheet submission is not frozen.");

        employee.TimesheetSubmissionFrozen = false;
        employee.TimesheetFrozenAt = null;
        employee.UpdatedAt = DateTime.UtcNow;
        _employees.Update(employee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> AssignManagerAsync(
        int employeeUserId,
        int managerUserId,
        CancellationToken cancellationToken = default)
    {
        if (employeeUserId == managerUserId)
            return Result.Failure("An employee cannot be their own manager.");

        var employee = await _employees.GetByUserIdAsync(employeeUserId, cancellationToken);
        if (employee is null)
            return Result.Failure($"No employee profile exists for user ID {employeeUserId}.");

        var manager = await _users.GetByIdAsync(managerUserId, cancellationToken);
        if (manager is null)
            return Result.Failure($"Manager (user ID {managerUserId}) not found.");
        if (manager.Role != UserRole.Manager)
            return Result.Failure($"User {manager.Username} is not a Manager.");
        if (!manager.IsActive)
            return Result.Failure($"Manager {manager.Username} is inactive.");

        employee.ManagerUserId = managerUserId;
        employee.UpdatedAt = DateTime.UtcNow;
        _employees.Update(employee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
