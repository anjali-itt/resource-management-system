using PRM.Contracts.Common;

namespace PRM.Application.Ai;

public interface ILlmClient
{
    bool IsAvailable { get; }
    Task<Result<string>> CompleteAsync(string prompt, CancellationToken cancellationToken = default);
}
