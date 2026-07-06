using PRM.Contracts.Common;

namespace PRM.Contracts.Ai;

public interface IAiSkillMatcherService
{
    Task<Result<SkillMatchResponse>> MatchAsync(SkillMatchRequest request, CancellationToken cancellationToken = default);
}
