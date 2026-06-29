using PRM.Contracts.Common;

namespace PRM.Contracts.Users;

public interface IUserManagementService
{
    Task<Result<int>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<UserListItem>>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<UserListItem>> FindAsync(string usernameOrId, CancellationToken cancellationToken = default);
    Task<Result> ResetPasswordAsync(int userId, string newTemporaryPassword, CancellationToken cancellationToken = default);
    Task<Result> DeactivateAsync(int userId, CancellationToken cancellationToken = default);
    Task<Result> ReactivateAsync(int userId, CancellationToken cancellationToken = default);
}
