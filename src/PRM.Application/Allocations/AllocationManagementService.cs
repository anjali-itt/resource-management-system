using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Allocations;
using PRM.Contracts.Common;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Allocations;

public sealed class AllocationManagementService : IAllocationService
{
    private const int MaxUtilisationPercent = 100;

    private readonly IAllocationRepository _allocations;
    private readonly IEmployeeRepository _employees;
    private readonly IProjectRepository _projects;
    private readonly IUnitOfWork _unitOfWork;

    public AllocationManagementService(
        IAllocationRepository allocations,
        IEmployeeRepository employees,
        IProjectRepository projects,
        IUnitOfWork unitOfWork)
    {
        _allocations = allocations;
        _employees = employees;
        _projects = projects;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> CreateAsync(int managerUserId, CreateAllocationRequest request, CancellationToken cancellationToken = default)
    {
        if (request.UtilisationPercent <= 0 || request.UtilisationPercent > MaxUtilisationPercent)
            return Result<int>.Failure($"Utilisation must be between 1 and {MaxUtilisationPercent}%.");
        if (request.FromDate.Date >= request.ToDate.Date)
            return Result<int>.Failure("From date must be before To date.");

        var employee = await _employees.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee is null) return Result<int>.Failure($"Employee {request.EmployeeId} not found.");
        if (!employee.IsActive) return Result<int>.Failure("Cannot allocate to an inactive employee.");

        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null) return Result<int>.Failure($"Project {request.ProjectId} not found.");
        if (project.ManagerUserId != managerUserId)
            return Result<int>.Failure("You can only allocate resources to projects you manage.");
        if (project.Status != ProjectStatus.PLANNED && project.Status != ProjectStatus.ACTIVE)
            return Result<int>.Failure($"Project '{project.Name}' is not accepting allocations (status: {project.Status}).");

        var fromDate = request.FromDate.Date;
        var toDate = request.ToDate.Date;
        if (fromDate < project.StartDate.Date || toDate > project.EndDate.Date)
            return Result<int>.Failure(
                $"Allocation window must fall within project dates ({project.StartDate:dd-MM-yyyy} to {project.EndDate:dd-MM-yyyy}).");

        var overlapping = await _allocations.ListActiveForEmployeeInWindowAsync(request.EmployeeId, fromDate, toDate, cancellationToken);
        var existingUtil = overlapping.Sum(a => a.UtilisationPercent);
        if (existingUtil + request.UtilisationPercent > MaxUtilisationPercent)
            return Result<int>.Failure(
                $"Over-allocation: employee already has {existingUtil}% allocated in this window; adding {request.UtilisationPercent}% exceeds {MaxUtilisationPercent}%.");

        var now = DateTime.UtcNow;
        var allocation = new Allocation
        {
            EmployeeId = request.EmployeeId,
            ProjectId = request.ProjectId,
            UtilisationPercent = request.UtilisationPercent,
            FromDate = fromDate,
            ToDate = toDate,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };

        await _allocations.AddAsync(allocation, cancellationToken);

        if (employee.Status != EmployeeStatus.ALLOCATED)
        {
            employee.Status = EmployeeStatus.ALLOCATED;
            employee.UpdatedAt = now;
            _employees.Update(employee);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(allocation.Id);
    }

    public async Task<Result<IReadOnlyList<AllocationListItem>>> ListAllAsync(CancellationToken cancellationToken = default)
    {
        var allocations = await _allocations.ListAllAsync(cancellationToken);
        var items = allocations
            .Select(a => new AllocationListItem(
                a.Id,
                a.EmployeeId,
                a.Employee?.User?.FullName ?? $"Employee #{a.EmployeeId}",
                a.ProjectId,
                a.Project?.Name ?? $"Project #{a.ProjectId}",
                a.UtilisationPercent,
                a.FromDate,
                a.ToDate,
                a.IsActive))
            .ToList();

        return Result<IReadOnlyList<AllocationListItem>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<ResourceDashboardRow>>> GetResourceDashboardAsync(CancellationToken cancellationToken = default)
    {
        var employees = await _employees.ListAllAsync(cancellationToken);
        var activeEmployees = employees.Where(e => e.IsActive).ToList();
        var employeeIds = activeEmployees.Select(e => e.Id).ToList();
        var allocations = await _allocations.ListActiveForEmployeesAsync(employeeIds, cancellationToken);

        var today = DateTime.UtcNow.Date;
        var rows = activeEmployees.Select(e =>
        {
            var current = allocations
                .Where(a => a.EmployeeId == e.Id && a.FromDate.Date <= today && a.ToDate.Date >= today)
                .ToList();

            var util = current.Sum(a => a.UtilisationPercent);
            var projects = current
                .Select(a => a.Project?.Name ?? $"Project #{a.ProjectId}")
                .Distinct()
                .ToList();

            return new ResourceDashboardRow(
                e.Id,
                e.User?.FullName ?? string.Empty,
                e.Department,
                e.Status,
                util,
                projects);
        }).ToList();

        return Result<IReadOnlyList<ResourceDashboardRow>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<MyAllocationItem>>> ListMyAllocationsAsync(int userId, CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByUserIdAsync(userId, cancellationToken);
        if (employee is null)
            return Result<IReadOnlyList<MyAllocationItem>>.Failure("No employee profile linked to your account.");

        var allocations = await _allocations.ListActiveForEmployeeAsync(employee.Id, cancellationToken);
        var items = allocations
            .Select(a => new MyAllocationItem(
                a.Id,
                a.ProjectId,
                a.Project?.Name ?? $"Project #{a.ProjectId}",
                a.UtilisationPercent,
                a.FromDate,
                a.ToDate,
                a.IsActive))
            .ToList();

        return Result<IReadOnlyList<MyAllocationItem>>.Success(items);
    }
}
