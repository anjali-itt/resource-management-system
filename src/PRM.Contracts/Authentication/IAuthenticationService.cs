using PRM.Contracts.Common;

namespace PRM.Contracts.Authentication;

public interface IAuthenticationService
{
    Task<Result<AuthenticatedUser>> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
    Task<Result> ChangePasswordAsync(int userId, string newPassword, CancellationToken cancellationToken = default);
}
