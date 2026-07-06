using PRM.Client.Http;
using PRM.Contracts.Ai;
using PRM.Contracts.Common;

namespace PRM.Client.Ai;

internal sealed class AiRiskSummaryApiClient : IAiRiskSummaryService
{
    private readonly HttpClient _http;

    public AiRiskSummaryApiClient(HttpClient http) => _http = http;

    public async Task<Result<RiskSummaryDto>> GenerateAsync(
        int projectId,
        int requestingUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsync($"/api/ai/projects/{projectId}/risk-summary", content: null, cancellationToken);
        return await response.ToResultAsync<RiskSummaryDto>(cancellationToken);
    }
}
