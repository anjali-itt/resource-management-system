using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Common;
using PRM.Contracts.Users;

namespace PRM.Client.Users;

internal sealed class UserManagementApiClient : IUserManagementService
{
    private const string BasePath = "/api/users";

    private readonly HttpClient _http;

    public UserManagementApiClient(HttpClient http) => _http = http;

    public async Task<Result<int>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync($"{BasePath}/", request, cancellationToken);
        var mapped = await response.ToResultAsync<CreatedIdResponse>(cancellationToken);
        return mapped.IsSuccess
            ? Result<int>.Success(mapped.Value!.Id)
            : Result<int>.Failure(mapped.Error);
    }

    public async Task<Result<IReadOnlyList<UserListItem>>> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"{BasePath}/", cancellationToken);
        var mapped = await response.ToResultAsync<List<UserListItem>>(cancellationToken);
        return mapped.IsSuccess
            ? Result<IReadOnlyList<UserListItem>>.Success(mapped.Value!)
            : Result<IReadOnlyList<UserListItem>>.Failure(mapped.Error);
    }

    public async Task<Result<UserListItem>> FindAsync(string usernameOrId, CancellationToken cancellationToken = default)
    {
        var encoded = Uri.EscapeDataString(usernameOrId);
        var response = await _http.GetAsync($"{BasePath}/lookup?usernameOrId={encoded}", cancellationToken);
        return await response.ToResultAsync<UserListItem>(cancellationToken);
    }

    public async Task<Result> ResetPasswordAsync(int userId, string newTemporaryPassword, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync(
            $"{BasePath}/{userId}/reset-password",
            new { newPassword = newTemporaryPassword },
            cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    public async Task<Result> DeactivateAsync(int userId, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsync($"{BasePath}/{userId}/deactivate", content: null, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    public async Task<Result> ReactivateAsync(int userId, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsync($"{BasePath}/{userId}/reactivate", content: null, cancellationToken);
        return await response.ToResultAsync(cancellationToken);
    }

    private sealed record CreatedIdResponse(int Id);
}
