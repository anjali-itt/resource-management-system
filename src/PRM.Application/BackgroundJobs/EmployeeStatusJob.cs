using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Enums;

namespace PRM.Application.BackgroundJobs;

public sealed class EmployeeStatusJob : IBackgroundJob
{
    private readonly IEmployeeRepository _employees;
    private readonly IAllocationRepository _allocations;
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeStatusJob(
        IEmployeeRepository employees,
        IAllocationRepository allocations,
        IUnitOfWork unitOfWork)
    {
        _employees = employees;
        _allocations = allocations;
        _unitOfWork = unitOfWork;
    }

    public string Name => nameof(EmployeeStatusJob);

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var employees = await _employees.ListAllAsync(cancellationToken);
        var activeEmployees = employees.Where(e => e.IsActive).ToList();
        if (activeEmployees.Count == 0) return;

        var employeeIds = activeEmployees.Select(e => e.Id).ToList();
        var allocations = await _allocations.ListActiveForEmployeesAsync(employeeIds, cancellationToken);

        var today = DateTime.UtcNow.Date;
        var allocatedIds = allocations
            .Where(a => a.FromDate.Date <= today && a.ToDate.Date >= today)
            .Select(a => a.EmployeeId)
            .ToHashSet();

        var changed = false;
        var now = DateTime.UtcNow;

        foreach (var employee in activeEmployees)
        {
            var expected = allocatedIds.Contains(employee.Id) ? EmployeeStatus.ALLOCATED : EmployeeStatus.BENCH;
            if (employee.Status == expected) continue;

            employee.Status = expected;
            employee.UpdatedAt = now;
            _employees.Update(employee);
            changed = true;
        }

        if (changed)
            await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
