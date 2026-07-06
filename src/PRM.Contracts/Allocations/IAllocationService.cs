using PRM.Contracts.Common;

namespace PRM.Contracts.Allocations;

public interface IAllocationService
{
    Task<Result<int>> CreateAsync(int managerUserId, CreateAllocationRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<AllocationListItem>>> ListAllAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ResourceDashboardRow>>> GetResourceDashboardAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MyAllocationItem>>> ListMyAllocationsAsync(int userId, CancellationToken cancellationToken = default);
}
