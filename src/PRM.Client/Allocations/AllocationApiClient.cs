using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Allocations;
using PRM.Contracts.Common;

namespace PRM.Client.Allocations;

internal sealed class AllocationApiClient : IAllocationService
{
    private readonly HttpClient _http;

    public AllocationApiClient(HttpClient http) => _http = http;

    public async Task<Result<int>> CreateAsync(int managerUserId, CreateAllocationRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("/api/allocations/", request, cancellationToken);
        var mapped = await response.ToResultAsync<CreatedIdResponse>(cancellationToken);
        return mapped.IsSuccess
            ? Result<int>.Success(mapped.Value!.Id)
            : Result<int>.Failure(mapped.Error);
    }

    public async Task<Result<IReadOnlyList<AllocationListItem>>> ListAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync("/api/allocations", cancellationToken);
        var mapped = await response.ToResultAsync<List<AllocationListItem>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<AllocationListItem>>.Success(mapped.Value!)
            : Result<IReadOnlyList<AllocationListItem>>.Failure(mapped.Error);
    }

    public async Task<Result<IReadOnlyList<ResourceDashboardRow>>> GetResourceDashboardAsync(CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync("/api/dashboard/resources", cancellationToken);
        var mapped = await response.ToResultAsync<List<ResourceDashboardRow>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<ResourceDashboardRow>>.Success(mapped.Value!)
            : Result<IReadOnlyList<ResourceDashboardRow>>.Failure(mapped.Error);
    }

    public async Task<Result<IReadOnlyList<MyAllocationItem>>> ListMyAllocationsAsync(int userId, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync("/api/me/allocations", cancellationToken);
        var mapped = await response.ToResultAsync<List<MyAllocationItem>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<MyAllocationItem>>.Success(mapped.Value!)
            : Result<IReadOnlyList<MyAllocationItem>>.Failure(mapped.Error);
    }

    private sealed record CreatedIdResponse(int Id);
}
