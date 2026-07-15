using PRM.Client.Http;
using PRM.Contracts.ActivityTags;
using PRM.Contracts.Common;

namespace PRM.Client.ActivityTags;

internal sealed class ActivityTagApiClient : IActivityTagService
{
    private const string BasePath = "/api/activity-tags";

    private readonly HttpClient _http;

    public ActivityTagApiClient(HttpClient http) => _http = http;

    public async Task<Result<IReadOnlyList<ActivityTagItem>>> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"{BasePath}/", cancellationToken);
        var mapped = await response.ToResultAsync<List<ActivityTagItem>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<ActivityTagItem>>.Success(mapped.Value!)
            : Result<IReadOnlyList<ActivityTagItem>>.Failure(mapped.Error);
    }
}
