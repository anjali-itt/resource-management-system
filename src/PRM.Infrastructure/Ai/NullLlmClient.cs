using PRM.Application.Ai;
using PRM.Contracts.Common;

namespace PRM.Infrastructure.Ai;

internal sealed class NullLlmClient : ILlmClient
{
    public bool IsAvailable => false;

    public Task<Result<string>> CompleteAsync(string prompt, CancellationToken cancellationToken = default)
        => Task.FromResult(Result<string>.Failure("LLM provider is disabled."));
}
