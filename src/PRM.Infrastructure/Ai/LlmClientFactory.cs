using System.Net.Http;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Ai;
using PRM.Domain.Enums;

namespace PRM.Infrastructure.Ai;

internal sealed class LlmClientFactory : ILlmClientFactory
{
    private readonly ISystemConfigRepository _systemConfig;
    private readonly IHttpClientFactory _httpClientFactory;

    public LlmClientFactory(ISystemConfigRepository systemConfig, IHttpClientFactory httpClientFactory)
    {
        _systemConfig = systemConfig;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ILlmClient> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var config = await _systemConfig.GetAsync(cancellationToken);
        if (config is null || config.LlmProvider == LlmProvider.NONE)
            return new NullLlmClient();

        return config.LlmProvider switch
        {
            LlmProvider.OLLAMA_GEMMA => BuildOllamaGemma(config.LlmEndpoint, config.LlmModel, config.LlmApiKey),
            LlmProvider.GEMINI => BuildGemini(config.LlmEndpoint, config.LlmModel, config.LlmApiKey),
            _ => new NullLlmClient(),
        };
    }

    private OllamaGemmaLlmClient BuildOllamaGemma(string endpoint, string model, string apiKey)
    {
        var http = _httpClientFactory.CreateClient(nameof(OllamaGemmaLlmClient));
        return new OllamaGemmaLlmClient(http, endpoint, model, apiKey);
    }

    private GeminiLlmClient BuildGemini(string endpoint, string model, string apiKey)
    {
        var http = _httpClientFactory.CreateClient(nameof(GeminiLlmClient));
        return new GeminiLlmClient(http, endpoint, model, apiKey);
    }
}
