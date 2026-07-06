using PRM.Contracts.Common;

namespace PRM.Contracts.Ai;

public interface IAiTeamBuilderService
{
    Task<Result<TeamBuilderResponse>> BuildAsync(TeamBuilderRequest request, CancellationToken cancellationToken = default);
}
