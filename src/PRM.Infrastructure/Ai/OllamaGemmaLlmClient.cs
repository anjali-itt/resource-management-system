using System.Net.Http.Json;
using System.Text.Json.Serialization;
using PRM.Application.Ai;
using PRM.Contracts.Common;

namespace PRM.Infrastructure.Ai;

internal sealed class OllamaGemmaLlmClient : ILlmClient
{
    private const string GeneratePath = "/api/generate";
    private const string ApiKeyHeader = "apikey";
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(45);

    private readonly HttpClient _http;
    private readonly string _model;
    private readonly string? _apiKey;

    public OllamaGemmaLlmClient(HttpClient http, string endpoint, string model, string? apiKey)
    {
        _http = http;
        _http.BaseAddress = new Uri(endpoint);
        _http.Timeout = RequestTimeout;
        _model = model;
        _apiKey = string.IsNullOrWhiteSpace(apiKey) ? null : apiKey;
    }

    public bool IsAvailable => true;

    public async Task<Result<string>> CompleteAsync(string prompt, CancellationToken cancellationToken = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, GeneratePath)
            {
                Content = JsonContent.Create(new OllamaGenerateRequest(_model, prompt, false)),
            };

            if (_apiKey is not null)
                request.Headers.Add(ApiKeyHeader, _apiKey);

            using var response = await _http.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return Result<string>.Failure($"LLM call failed with HTTP {(int)response.StatusCode}.");

            var payload = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);
            if (payload is null || string.IsNullOrWhiteSpace(payload.Response))
                return Result<string>.Failure("LLM returned an empty response.");

            return Result<string>.Success(payload.Response.Trim());
        }
        catch (TaskCanceledException)
        {
            return Result<string>.Failure("LLM call timed out.");
        }
        catch (HttpRequestException ex)
        {
            return Result<string>.Failure($"LLM endpoint unreachable: {ex.Message}");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"LLM call failed: {ex.Message}");
        }
    }

    private sealed record OllamaGenerateRequest(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("prompt")] string Prompt,
        [property: JsonPropertyName("stream")] bool Stream);

    private sealed record OllamaGenerateResponse(
        [property: JsonPropertyName("response")] string Response);
}
