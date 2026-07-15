using PRM.Domain.Entities;

namespace PRM.Application.Abstractions.Persistence;

public interface IAllocationRepository
{
    Task<Allocation?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Allocation>> ListAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Allocation>> ListActiveForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Allocation>> ListActiveForEmployeesAsync(IReadOnlyCollection<int> employeeIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Allocation>> ListActiveForEmployeeInWindowAsync(int employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task AddAsync(Allocation allocation, CancellationToken cancellationToken = default);
}
