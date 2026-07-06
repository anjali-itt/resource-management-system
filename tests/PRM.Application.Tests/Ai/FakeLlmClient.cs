using PRM.Application.Ai;
using PRM.Contracts.Common;

namespace PRM.Application.Tests.Ai;

internal sealed class FakeLlmClient : ILlmClient
{
    private readonly Result<string> _result;

    public FakeLlmClient(bool isAvailable, Result<string> result)
    {
        IsAvailable = isAvailable;
        _result = result;
    }

    public bool IsAvailable { get; }

    public Task<Result<string>> CompleteAsync(string prompt, CancellationToken cancellationToken = default)
        => Task.FromResult(_result);

    public static FakeLlmClient Succeeds(string response) => new(true, Result<string>.Success(response));
    public static FakeLlmClient Fails(string error = "boom") => new(true, Result<string>.Failure(error));
    public static FakeLlmClient Disabled() => new(false, Result<string>.Failure("disabled"));
}

internal sealed class FakeLlmClientFactory : ILlmClientFactory
{
    private readonly ILlmClient _client;
    public FakeLlmClientFactory(ILlmClient client) => _client = client;
    public Task<ILlmClient> GetActiveAsync(CancellationToken cancellationToken = default) => Task.FromResult(_client);
}
