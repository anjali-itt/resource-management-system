using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Authentication;
using PRM.Contracts.Common;

namespace PRM.Client.Authentication;

internal sealed class AuthenticationApiClient : IAuthenticationService
{
    private const string LoginPath = "/api/auth/login";
    private const string ChangePasswordPath = "/api/auth/change-password";

    private readonly HttpClient _http;
    private readonly ITokenStore _tokenStore;

    public AuthenticationApiClient(HttpClient http, ITokenStore tokenStore)
    {
        _http = http;
        _tokenStore = tokenStore;
    }

    public async Task<Result<AuthenticatedUser>> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync(
            LoginPath,
            new { username, password },
            cancellationToken);

        var mapped = await response.ToResultAsync<LoginResponse>(cancellationToken);
        if (!mapped.IsSuccess)
            return Result<AuthenticatedUser>.Failure(mapped.Error);

        _tokenStore.Set(mapped.Value!.Token);
        return Result<AuthenticatedUser>.Success(mapped.Value.User);
    }

    public async Task<Result> ChangePasswordAsync(
        int userId,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync(
            ChangePasswordPath,
            new { newPassword },
            cancellationToken);

        return await response.ToResultAsync(cancellationToken);
    }
}
