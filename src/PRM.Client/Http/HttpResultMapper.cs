using System.Net;
using System.Net.Http.Json;
using PRM.Contracts.Common;

namespace PRM.Client.Http;

internal static class HttpResultMapper
{
    public static async Task<Result> ToResultAsync(this HttpResponseMessage response, CancellationToken cancellationToken = default)
    {
        if (response.IsSuccessStatusCode)
            return Result.Success();

        var error = await ExtractErrorAsync(response, cancellationToken);
        return Result.Failure(error);
    }

    public static async Task<Result<T>> ToResultAsync<T>(this HttpResponseMessage response, CancellationToken cancellationToken = default)
    {
        if (response.IsSuccessStatusCode)
        {
            var value = await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            if (value is null) return Result<T>.Failure("Server returned an empty response.");
            return Result<T>.Success(value);
        }

        var error = await ExtractErrorAsync(response, cancellationToken);
        return Result<T>.Failure(error);
    }

    private static async Task<string> ExtractErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var payload = await response.Content.ReadFromJsonAsync<ApiError>(cancellationToken: cancellationToken);
            if (!string.IsNullOrWhiteSpace(payload?.Error))
                return payload.Error;
        }
        catch
        {
            // fall through to status-based message
        }

        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Not authenticated.",
            HttpStatusCode.Forbidden => "You are not authorized for this action.",
            HttpStatusCode.NotFound => "Not found.",
            _ => $"Server error ({(int)response.StatusCode})."
        };
    }
}
