namespace PRM.Application.Ai;

public interface ILlmClientFactory
{
    Task<ILlmClient> GetActiveAsync(CancellationToken cancellationToken = default);
}
