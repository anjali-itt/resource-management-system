using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Repositories;

internal sealed class TimesheetRepository : ITimesheetRepository
{
    private readonly AppDbContext _dbContext;

    public TimesheetRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<Timesheet?> GetByEmployeeAndWeekAsync(int employeeId, DateTime weekStartDate, CancellationToken cancellationToken = default)
        => _dbContext.Timesheets
            .Include(t => t.Entries).ThenInclude(e => e.Project)
            .Include(t => t.Entries).ThenInclude(e => e.ActivityTag)
            .FirstOrDefaultAsync(t => t.EmployeeId == employeeId && t.WeekStartDate == weekStartDate, cancellationToken);

    public async Task<IReadOnlyList<Timesheet>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default)
        => await _dbContext.Timesheets
            .Include(t => t.Entries).ThenInclude(e => e.Project)
            .Include(t => t.Entries).ThenInclude(e => e.ActivityTag)
            .Where(t => t.EmployeeId == employeeId)
            .OrderByDescending(t => t.WeekStartDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Timesheet>> ListForManagerAsync(int managerUserId, CancellationToken cancellationToken = default)
        => await _dbContext.Timesheets
            .Include(t => t.Employee).ThenInclude(e => e!.User)
            .Include(t => t.Entries).ThenInclude(e => e.Project)
            .Include(t => t.Entries).ThenInclude(e => e.ActivityTag)
            .Where(t => t.Employee != null && t.Employee.ManagerUserId == managerUserId)
            .OrderByDescending(t => t.WeekStartDate)
            .ThenBy(t => t.EmployeeId)
            .ToListAsync(cancellationToken);

    public async Task<ProjectTimesheetStats> GetProjectStatsAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var entriesQuery = _dbContext.TimesheetEntries.Where(e => e.ProjectId == projectId);
        var totalHours = await entriesQuery.SumAsync(e => (int?)e.HoursWorked, cancellationToken) ?? 0;
        var entryCount = await entriesQuery.CountAsync(cancellationToken);

        var employeeIdsWithProjectEntries = await _dbContext.TimesheetEntries
            .Where(e => e.ProjectId == projectId)
            .Select(e => e.Timesheet!.EmployeeId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var missedCount = employeeIdsWithProjectEntries.Count == 0
            ? 0
            : await _dbContext.Timesheets
                .CountAsync(
                    t => employeeIdsWithProjectEntries.Contains(t.EmployeeId)
                         && t.Status == Domain.Enums.TimesheetStatus.MISSED,
                    cancellationToken);

        return new ProjectTimesheetStats(totalHours, entryCount, missedCount);
    }

    public async Task<IReadOnlyList<Timesheet>> ListPendingMissedAsync(CancellationToken cancellationToken = default)
        => await _dbContext.Timesheets
            .Include(t => t.Employee).ThenInclude(e => e!.User)
            .Include(t => t.Employee).ThenInclude(e => e!.Manager)
            .Where(t => t.Status == Domain.Enums.TimesheetStatus.MISSED
                        && t.ReminderCount < 3
                        && t.Employee != null
                        && t.Employee.IsActive)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Timesheet timesheet, CancellationToken cancellationToken = default)
        => await _dbContext.Timesheets.AddAsync(timesheet, cancellationToken);

    public void Update(Timesheet timesheet) => _dbContext.Timesheets.Update(timesheet);
}
