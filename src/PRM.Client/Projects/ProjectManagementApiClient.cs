using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Common;
using PRM.Contracts.Projects;

namespace PRM.Client.Projects;

internal sealed class ProjectManagementApiClient : IProjectManagementService
{
    private const string BasePath = "/api/projects";

    private readonly HttpClient _http;

    public ProjectManagementApiClient(HttpClient http) => _http = http;

    public async Task<Result<int>> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync($"{BasePath}/", request, cancellationToken);
        var mapped = await response.ToResultAsync<CreatedIdResponse>(cancellationToken);
        return mapped.IsSuccess
            ? Result<int>.Success(mapped.Value!.Id)
            : Result<int>.Failure(mapped.Error);
    }

    public async Task<Result<IReadOnlyList<ProjectListItem>>> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"{BasePath}/", cancellationToken);
        var mapped = await response.ToResultAsync<List<ProjectListItem>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<ProjectListItem>>.Success(mapped.Value!)
            : Result<IReadOnlyList<ProjectListItem>>.Failure(mapped.Error);
    }

    public async Task<Result<IReadOnlyList<ProjectListItem>>> ListForManagerAsync(int managerUserId, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"{BasePath}/mine", cancellationToken);
        var mapped = await response.ToResultAsync<List<ProjectListItem>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<ProjectListItem>>.Success(mapped.Value!)
            : Result<IReadOnlyList<ProjectListItem>>.Failure(mapped.Error);
    }

    public async Task<Result<ProjectDetail>> GetByIdAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"{BasePath}/{projectId}", cancellationToken);
        return await response.ToResultAsync<ProjectDetail>(cancellationToken);
    }

    public async Task<Result> UpdateAsync(int projectId, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PutAsJsonAsync($"{BasePath}/{projectId}", request, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    private sealed record CreatedIdResponse(int Id);
}
