using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Ai;
using PRM.Contracts.Common;

namespace PRM.Client.Ai;

internal sealed class AiSkillMatcherApiClient : IAiSkillMatcherService
{
    private readonly HttpClient _http;

    public AiSkillMatcherApiClient(HttpClient http) => _http = http;

    public async Task<Result<SkillMatchResponse>> MatchAsync(SkillMatchRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("/api/ai/skill-matcher", request, cancellationToken);
        return await response.ToResultAsync<SkillMatchResponse>(cancellationToken);
    }
}
