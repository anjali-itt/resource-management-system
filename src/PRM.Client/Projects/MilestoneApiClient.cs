using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Common;
using PRM.Contracts.Projects.Milestones;

namespace PRM.Client.Projects;

internal sealed class MilestoneApiClient : IMilestoneService
{
    private readonly HttpClient _http;

    public MilestoneApiClient(HttpClient http) => _http = http;

    public async Task<Result<IReadOnlyList<MilestoneItem>>> ListForProjectAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync(Path(projectId), cancellationToken);
        var mapped = await response.ToResultAsync<List<MilestoneItem>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<MilestoneItem>>.Success(mapped.Value!)
            : Result<IReadOnlyList<MilestoneItem>>.Failure(mapped.Error);
    }

    public async Task<Result> AddAsync(int projectId, AddMilestoneRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync(Path(projectId), request, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    public async Task<Result> UpdateStatusAsync(int projectId, int milestoneId, UpdateMilestoneStatusRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PutAsJsonAsync($"{Path(projectId)}{milestoneId}/status", request, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    private static string Path(int projectId) => $"/api/projects/{projectId}/milestones/";
}
