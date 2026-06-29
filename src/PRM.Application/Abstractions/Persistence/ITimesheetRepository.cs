using PRM.Domain.Entities;

namespace PRM.Application.Abstractions.Persistence;

public interface ITimesheetRepository
{
    Task<Timesheet?> GetByEmployeeAndWeekAsync(int employeeId, DateTime weekStartDate, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Timesheet>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
    Task AddAsync(Timesheet timesheet, CancellationToken cancellationToken = default);
}
