using PRM.Application.Abstractions.Persistence;
using PRM.Application.Abstractions.Security;
using PRM.Contracts.Authentication;
using PRM.Contracts.Common;

namespace PRM.Application.Authentication;

public sealed class AuthenticationService : IAuthenticationService
{
    private const string InvalidCredentialsMessage = "Invalid username or password.";

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public AuthenticationService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthenticatedUser>> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return Result<AuthenticatedUser>.Failure("Username and password are required.");

        var user = await _users.GetByUsernameAsync(username, cancellationToken);
        if (user is null || !user.IsActive)
            return Result<AuthenticatedUser>.Failure(InvalidCredentialsMessage);

        if (!_passwordHasher.Verify(password, user.PasswordHash))
            return Result<AuthenticatedUser>.Failure(InvalidCredentialsMessage);

        var authenticated = new AuthenticatedUser(
            user.Id,
            user.FullName,
            user.Role,
            user.ForcePasswordChange);

        return Result<AuthenticatedUser>.Success(authenticated);
    }

    public async Task<Result> ChangePasswordAsync(
        int userId,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var policyResult = PasswordPolicy.Validate(newPassword);
        if (!policyResult.IsSuccess)
            return policyResult;

        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return Result.Failure("User not found.");

        user.PasswordHash = _passwordHasher.Hash(newPassword);
        user.ForcePasswordChange = false;
        user.UpdatedAt = DateTime.UtcNow;

        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
