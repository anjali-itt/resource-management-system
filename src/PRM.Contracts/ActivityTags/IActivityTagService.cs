using PRM.Contracts.Common;

namespace PRM.Contracts.ActivityTags;

public interface IActivityTagService
{
    Task<Result<IReadOnlyList<ActivityTagItem>>> ListAsync(CancellationToken cancellationToken = default);
}
