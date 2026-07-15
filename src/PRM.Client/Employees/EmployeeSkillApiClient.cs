using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Common;
using PRM.Contracts.Employees.Skills;

namespace PRM.Client.Employees;

internal sealed class EmployeeSkillApiClient : IEmployeeSkillService
{
    private readonly HttpClient _http;

    public EmployeeSkillApiClient(HttpClient http) => _http = http;

    public async Task<Result<IReadOnlyList<EmployeeSkillItem>>> ListForEmployeeAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync(Path(employeeId), cancellationToken);
        var mapped = await response.ToResultAsync<List<EmployeeSkillItem>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<EmployeeSkillItem>>.Success(mapped.Value!)
            : Result<IReadOnlyList<EmployeeSkillItem>>.Failure(mapped.Error);
    }

    public async Task<Result> AddAsync(int employeeId, AddSkillRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync(Path(employeeId), request, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    public async Task<Result> UpdateProficiencyAsync(
        int employeeId,
        int skillId,
        UpdateProficiencyRequest request,
        CancellationToken cancellationToken = default)
    {
        var response = await _http.PutAsJsonAsync($"{Path(employeeId)}/{skillId}", request, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    public async Task<Result> RemoveAsync(int employeeId, int skillId, CancellationToken cancellationToken = default)
    {
        var response = await _http.DeleteAsync($"{Path(employeeId)}/{skillId}", cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    private static string Path(int employeeId) => $"/api/employees/{employeeId}/skills/";
}
