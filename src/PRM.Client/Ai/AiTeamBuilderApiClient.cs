using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Ai;
using PRM.Contracts.Common;

namespace PRM.Client.Ai;

internal sealed class AiTeamBuilderApiClient : IAiTeamBuilderService
{
    private readonly HttpClient _http;

    public AiTeamBuilderApiClient(HttpClient http) => _http = http;

    public async Task<Result<TeamBuilderResponse>> BuildAsync(TeamBuilderRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("/api/ai/team-builder", request, cancellationToken);
        return await response.ToResultAsync<TeamBuilderResponse>(cancellationToken);
    }
}
