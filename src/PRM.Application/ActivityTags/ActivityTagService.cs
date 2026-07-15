using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.ActivityTags;
using PRM.Contracts.Common;

namespace PRM.Application.ActivityTags;

public sealed class ActivityTagService : IActivityTagService
{
    private readonly IActivityTagRepository _repository;

    public ActivityTagService(IActivityTagRepository repository) => _repository = repository;

    public async Task<Result<IReadOnlyList<ActivityTagItem>>> ListAsync(CancellationToken cancellationToken = default)
    {
        var tags = await _repository.ListAsync(cancellationToken);
        IReadOnlyList<ActivityTagItem> items = tags
            .Select(t => new ActivityTagItem(t.Id, t.Name))
            .ToList();
        return Result<IReadOnlyList<ActivityTagItem>>.Success(items);
    }
}
