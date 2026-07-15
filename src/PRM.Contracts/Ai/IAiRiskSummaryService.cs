using PRM.Contracts.Common;

namespace PRM.Contracts.Ai;

public interface IAiRiskSummaryService
{
    Task<Result<RiskSummaryDto>> GenerateAsync(int projectId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default);
}
