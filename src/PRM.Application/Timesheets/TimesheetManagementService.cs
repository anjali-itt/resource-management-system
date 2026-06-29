using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Common;
using PRM.Contracts.Timesheets;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Timesheets;

public sealed class TimesheetManagementService : ITimesheetService
{
    public const int MaxWeeklyHours = 40;

    private readonly ITimesheetRepository _timesheets;
    private readonly IAllocationRepository _allocations;
    private readonly IEmployeeRepository _employees;
    private readonly IUnitOfWork _unitOfWork;

    public TimesheetManagementService(
        ITimesheetRepository timesheets,
        IAllocationRepository allocations,
        IEmployeeRepository employees,
        IUnitOfWork unitOfWork)
    {
        _timesheets = timesheets;
        _allocations = allocations;
        _employees = employees;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> SubmitAsync(int userId, SubmitTimesheetRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByUserIdAsync(userId, cancellationToken);
        if (employee is null) return Result<int>.Failure("No employee profile linked to your account.");

        var weekStart = request.WeekStartDate.Date;
        var weekEnd = weekStart.AddDays(6);
        var today = DateTime.UtcNow.Date;

        if (weekStart > today)
            return Result<int>.Failure("Cannot submit a timesheet for a future week.");

        var existing = await _timesheets.GetByEmployeeAndWeekAsync(employee.Id, weekStart, cancellationToken);
        if (existing is not null)
            return Result<int>.Failure("A timesheet for this week has already been submitted.");

        if (request.Entries.Count == 0)
            return Result<int>.Failure("Submit at least one project entry.");

        var entries = request.Entries.Where(e => e.HoursWorked > 0).ToList();
        if (entries.Count == 0)
            return Result<int>.Failure("Submit at least one entry with hours > 0.");

        var totalHours = entries.Sum(e => e.HoursWorked);
        if (totalHours > MaxWeeklyHours)
            return Result<int>.Failure($"Total weekly hours ({totalHours}) exceeds the cap of {MaxWeeklyHours}.");

        var allocations = await _allocations.ListActiveForEmployeeInWindowAsync(employee.Id, weekStart, weekEnd, cancellationToken);
        var allocByProject = allocations
            .GroupBy(a => a.ProjectId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.UtilisationPercent));

        foreach (var entry in entries)
        {
            if (entry.HoursWorked < 0)
                return Result<int>.Failure("Hours cannot be negative.");
            if (!allocByProject.TryGetValue(entry.ProjectId, out var util))
                return Result<int>.Failure($"You have no active allocation on project {entry.ProjectId} for the week of {weekStart:dd-MM-yyyy}.");

            var projectCap = util * MaxWeeklyHours / 100;
            if (entry.HoursWorked > projectCap)
                return Result<int>.Failure(
                    $"Hours on project {entry.ProjectId} ({entry.HoursWorked}) exceed the cap of {projectCap} for {util}% utilisation.");
        }

        var now = DateTime.UtcNow;
        var timesheet = new Timesheet
        {
            EmployeeId = employee.Id,
            WeekStartDate = weekStart,
            Status = TimesheetStatus.SUBMITTED,
            TotalHours = totalHours,
            SubmittedAt = now,
            CreatedAt = now,
            UpdatedAt = now,
            Entries = entries
                .Select(e => new TimesheetEntry { ProjectId = e.ProjectId, HoursWorked = e.HoursWorked })
                .ToList(),
        };

        await _timesheets.AddAsync(timesheet, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(timesheet.Id);
    }

    public async Task<Result<IReadOnlyList<TimesheetSummary>>> ListMineAsync(int userId, CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByUserIdAsync(userId, cancellationToken);
        if (employee is null)
            return Result<IReadOnlyList<TimesheetSummary>>.Failure("No employee profile linked to your account.");

        var timesheets = await _timesheets.ListForEmployeeAsync(employee.Id, cancellationToken);
        var items = timesheets
            .Select(t => new TimesheetSummary(
                t.Id,
                t.WeekStartDate,
                t.Status,
                t.TotalHours,
                t.SubmittedAt,
                t.Entries
                    .Select(e => new TimesheetEntryItem(
                        e.ProjectId,
                        e.Project?.Name ?? $"Project #{e.ProjectId}",
                        e.HoursWorked))
                    .ToList()))
            .ToList();

        return Result<IReadOnlyList<TimesheetSummary>>.Success(items);
    }
}
