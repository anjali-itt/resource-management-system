using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Common;
using PRM.Contracts.Timesheets;

namespace PRM.Client.Timesheets;

internal sealed class TimesheetApiClient : ITimesheetService
{
    private readonly HttpClient _http;

    public TimesheetApiClient(HttpClient http) => _http = http;

    public async Task<Result<int>> SubmitAsync(int userId, SubmitTimesheetRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("/api/timesheets/", request, cancellationToken);
        var mapped = await response.ToResultAsync<CreatedIdResponse>(cancellationToken);
        return mapped.IsSuccess
            ? Result<int>.Success(mapped.Value!.Id)
            : Result<int>.Failure(mapped.Error);
    }

    public async Task<Result<IReadOnlyList<TimesheetSummary>>> ListMineAsync(int userId, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync("/api/timesheets/mine", cancellationToken);
        var mapped = await response.ToResultAsync<List<TimesheetSummary>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<TimesheetSummary>>.Success(mapped.Value!)
            : Result<IReadOnlyList<TimesheetSummary>>.Failure(mapped.Error);
    }

    public async Task<Result<IReadOnlyList<TeamTimesheetSummary>>> ListForManagerAsync(int managerUserId, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync("/api/timesheets/team", cancellationToken);
        var mapped = await response.ToResultAsync<List<TeamTimesheetSummary>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<TeamTimesheetSummary>>.Success(mapped.Value!)
            : Result<IReadOnlyList<TeamTimesheetSummary>>.Failure(mapped.Error);
    }

    private sealed record CreatedIdResponse(int Id);
}
