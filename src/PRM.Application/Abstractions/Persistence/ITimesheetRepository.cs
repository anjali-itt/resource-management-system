using PRM.Domain.Entities;

namespace PRM.Application.Abstractions.Persistence;

public interface ITimesheetRepository
{
    Task<Timesheet?> GetByEmployeeAndWeekAsync(int employeeId, DateTime weekStartDate, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Timesheet>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Timesheet>> ListForManagerAsync(int managerUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Timesheet>> ListPendingMissedAsync(CancellationToken cancellationToken = default);
    Task<ProjectTimesheetStats> GetProjectStatsAsync(int projectId, CancellationToken cancellationToken = default);
    Task AddAsync(Timesheet timesheet, CancellationToken cancellationToken = default);
    void Update(Timesheet timesheet);
}

public sealed record ProjectTimesheetStats(int TotalHoursLogged, int EntryCount, int MissedTimesheetCount);

