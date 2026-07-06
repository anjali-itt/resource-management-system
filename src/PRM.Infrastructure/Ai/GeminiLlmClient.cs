using System.Net.Http.Json;
using System.Text.Json.Serialization;
using PRM.Application.Ai;
using PRM.Contracts.Common;

namespace PRM.Infrastructure.Ai;

internal sealed class GeminiLlmClient : ILlmClient
{
    private const string ApiKeyHeader = "x-goog-api-key";
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(45);

    private readonly HttpClient _http;
    private readonly string _model;
    private readonly string? _apiKey;

    public GeminiLlmClient(HttpClient http, string endpoint, string model, string? apiKey)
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
            var path = $"/v1beta/models/{_model}:generateContent";
            using var request = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = JsonContent.Create(new GeminiRequest(new[]
                {
                    new GeminiContent(new[] { new GeminiPart(prompt) }),
                })),
            };

            if (_apiKey is not null)
                request.Headers.Add(ApiKeyHeader, _apiKey);

            using var response = await _http.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return Result<string>.Failure($"LLM call failed with HTTP {(int)response.StatusCode}.");

            var payload = await response.Content.ReadFromJsonAsync<GeminiResponse>(
                cancellationToken: cancellationToken);

            var text = payload?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;
            if (string.IsNullOrWhiteSpace(text))
                return Result<string>.Failure("LLM returned an empty response.");

            return Result<string>.Success(text.Trim());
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

    private sealed record GeminiRequest(
        [property: JsonPropertyName("contents")] IReadOnlyList<GeminiContent> Contents);

    private sealed record GeminiContent(
        [property: JsonPropertyName("parts")] IReadOnlyList<GeminiPart> Parts);

    private sealed record GeminiPart(
        [property: JsonPropertyName("text")] string Text);

    private sealed record GeminiResponse(
        [property: JsonPropertyName("candidates")] IReadOnlyList<GeminiCandidate>? Candidates);

    private sealed record GeminiCandidate(
        [property: JsonPropertyName("content")] GeminiContent? Content);
}
