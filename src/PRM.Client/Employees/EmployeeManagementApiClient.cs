using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Common;
using PRM.Contracts.Employees;

namespace PRM.Client.Employees;

internal sealed class EmployeeManagementApiClient : IEmployeeManagementService
{
    private const string BasePath = "/api/employees";

    private readonly HttpClient _http;

    public EmployeeManagementApiClient(HttpClient http) => _http = http;

    public async Task<Result<IReadOnlyList<EmployeeListItem>>> ListAsync(EmployeeFilter filter, CancellationToken cancellationToken = default)
    {
        var query = BuildQuery(filter);
        var response = await _http.GetAsync($"{BasePath}/{query}", cancellationToken);
        var mapped = await response.ToResultAsync<List<EmployeeListItem>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<EmployeeListItem>>.Success(mapped.Value!)
            : Result<IReadOnlyList<EmployeeListItem>>.Failure(mapped.Error);
    }

    public async Task<Result<EmployeeDetail>> GetByIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"{BasePath}/{employeeId}", cancellationToken);
        return await response.ToResultAsync<EmployeeDetail>(cancellationToken);
    }

    public async Task<Result> UpdateAsync(int employeeId, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PutAsJsonAsync($"{BasePath}/{employeeId}", request, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    public async Task<Result> DeactivateAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsync($"{BasePath}/{employeeId}/deactivate", content: null, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    public async Task<Result> AssignManagerAsync(int employeeUserId, int managerUserId, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync(
            $"{BasePath}/assign-manager",
            new AssignManagerRequest(employeeUserId, managerUserId),
            cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    public async Task<Result> RestoreTimesheetAccessAsync(int employeeId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsync($"{BasePath}/{employeeId}/restore-timesheet-access", content: null, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    private static string BuildQuery(EmployeeFilter filter)
    {
        var parts = new List<string>();
        if (filter.Status is not null) parts.Add($"status={(int)filter.Status.Value}");
        if (!string.IsNullOrWhiteSpace(filter.Department))
            parts.Add($"department={Uri.EscapeDataString(filter.Department)}");
        return parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts);
    }
}
