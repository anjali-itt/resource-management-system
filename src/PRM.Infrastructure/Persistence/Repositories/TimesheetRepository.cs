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
            .FirstOrDefaultAsync(t => t.EmployeeId == employeeId && t.WeekStartDate == weekStartDate, cancellationToken);

    public async Task<IReadOnlyList<Timesheet>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default)
        => await _dbContext.Timesheets
            .Include(t => t.Entries).ThenInclude(e => e.Project)
            .Where(t => t.EmployeeId == employeeId)
            .OrderByDescending(t => t.WeekStartDate)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Timesheet timesheet, CancellationToken cancellationToken = default)
        => await _dbContext.Timesheets.AddAsync(timesheet, cancellationToken);
}
