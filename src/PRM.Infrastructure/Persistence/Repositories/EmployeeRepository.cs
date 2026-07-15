using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Persistence;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Repositories;

internal sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _dbContext;

    public EmployeeRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _dbContext.Employees
            .Include(e => e.User)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<Employee?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        => _dbContext.Employees
            .Include(e => e.User)
            .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<Employee>> ListAllAsync(CancellationToken cancellationToken = default)
        => await _dbContext.Employees
            .Include(e => e.User)
            .OrderBy(e => e.Id)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
        => await _dbContext.Employees.AddAsync(employee, cancellationToken);

    public void Update(Employee employee) => _dbContext.Employees.Update(employee);
}
