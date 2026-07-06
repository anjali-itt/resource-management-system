using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Repositories;

internal sealed class AllocationRepository : IAllocationRepository
{
    private readonly AppDbContext _dbContext;

    public AllocationRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<Allocation?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _dbContext.Allocations
            .Include(a => a.Project)
            .Include(a => a.Employee).ThenInclude(e => e!.User)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Allocation>> ListAllAsync(CancellationToken cancellationToken = default)
        => await _dbContext.Allocations
            .Include(a => a.Project)
            .Include(a => a.Employee).ThenInclude(e => e!.User)
            .OrderByDescending(a => a.FromDate)
            .ThenBy(a => a.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Allocation>> ListActiveForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default)
        => await _dbContext.Allocations
            .Include(a => a.Project)
            .Where(a => a.IsActive && a.EmployeeId == employeeId)
            .OrderBy(a => a.FromDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Allocation>> ListActiveForEmployeesAsync(IReadOnlyCollection<int> employeeIds, CancellationToken cancellationToken = default)
    {
        if (employeeIds.Count == 0) return Array.Empty<Allocation>();

        return await _dbContext.Allocations
            .Include(a => a.Project)
            .Where(a => a.IsActive && employeeIds.Contains(a.EmployeeId))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Allocation>> ListActiveForEmployeeInWindowAsync(int employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        => await _dbContext.Allocations
            .Include(a => a.Project)
            .Where(a => a.IsActive
                        && a.EmployeeId == employeeId
                        && a.FromDate <= toDate
                        && a.ToDate >= fromDate)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Allocation allocation, CancellationToken cancellationToken = default)
        => await _dbContext.Allocations.AddAsync(allocation, cancellationToken);
}
