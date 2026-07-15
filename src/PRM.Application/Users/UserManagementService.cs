using PRM.Application.Abstractions.Persistence;
using PRM.Application.Abstractions.Security;
using PRM.Contracts.Authentication;
using PRM.Contracts.Common;
using PRM.Contracts.Users;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Users;

public sealed class UserManagementService : IUserManagementService
{
    private readonly IUserRepository _users;
    private readonly IEmployeeRepository _employees;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public UserManagementService(
        IUserRepository users,
        IEmployeeRepository employees,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _employees = employees;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ValidateCreateRequest(request);
        if (!validation.IsSuccess)
            return Result<int>.Failure(validation.Error);

        var username = request.Username.Trim();
        var email = request.Email.Trim();

        if (await _users.ExistsByUsernameAsync(username, cancellationToken))
            return Result<int>.Failure($"Username '{username}' is already taken.");

        if (await _users.ExistsByEmailAsync(email, cancellationToken))
            return Result<int>.Failure($"Email '{email}' is already registered.");

        var now = DateTime.UtcNow;
        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Username = username,
            PasswordHash = _passwordHasher.Hash(request.TemporaryPassword),
            Role = request.Role,
            IsActive = true,
            ForcePasswordChange = true,
            CreatedAt = now,
            UpdatedAt = now,
        };

        await _users.AddAsync(user, cancellationToken);

        if (request.Role == UserRole.Employee)
        {
            var employeeProfile = new Employee
            {
                User = user,
                Department = string.Empty,
                Designation = string.Empty,
                Status = EmployeeStatus.BENCH,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now,
            };
            await _employees.AddAsync(employeeProfile, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(user.Id);
    }

    public async Task<Result<IReadOnlyList<UserListItem>>> ListAsync(CancellationToken cancellationToken = default)
    {
        var users = await _users.ListAllAsync(cancellationToken);
        var items = users.Select(ToListItem).ToList();
        return Result<IReadOnlyList<UserListItem>>.Success(items);
    }

    public async Task<Result<UserListItem>> FindAsync(string usernameOrId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(usernameOrId))
            return Result<UserListItem>.Failure("Username or ID is required.");

        var trimmed = usernameOrId.Trim();
        var user = int.TryParse(trimmed, out var id)
            ? await _users.GetByIdAsync(id, cancellationToken)
            : await _users.GetByUsernameAsync(trimmed, cancellationToken);

        if (user is null)
            return Result<UserListItem>.Failure($"No user found for '{trimmed}'.");

        return Result<UserListItem>.Success(ToListItem(user));
    }

    public async Task<Result> ResetPasswordAsync(int userId, string newTemporaryPassword, CancellationToken cancellationToken = default)
    {
        var policy = PasswordPolicy.Validate(newTemporaryPassword);
        if (!policy.IsSuccess)
            return policy;

        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return Result.Failure("User not found.");

        user.PasswordHash = _passwordHasher.Hash(newTemporaryPassword);
        user.ForcePasswordChange = true;
        user.UpdatedAt = DateTime.UtcNow;

        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeactivateAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return Result.Failure("User not found.");

        if (!user.IsActive)
            return Result.Failure("User is already inactive.");

        var now = DateTime.UtcNow;
        user.IsActive = false;
        user.UpdatedAt = now;
        _users.Update(user);

        await SyncEmployeeActiveFlagAsync(user.Id, isActive: false, now, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> ReactivateAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return Result.Failure("User not found.");

        if (user.IsActive)
            return Result.Failure("User is already active.");

        var now = DateTime.UtcNow;
        user.IsActive = true;
        user.UpdatedAt = now;
        _users.Update(user);

        await SyncEmployeeActiveFlagAsync(user.Id, isActive: true, now, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private async Task SyncEmployeeActiveFlagAsync(int userId, bool isActive, DateTime now, CancellationToken cancellationToken)
    {
        var employee = await _employees.GetByUserIdAsync(userId, cancellationToken);
        if (employee is null) return;

        employee.IsActive = isActive;
        employee.UpdatedAt = now;
        _employees.Update(employee);
    }

    private static Result ValidateCreateRequest(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
            return Result.Failure("Full name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            return Result.Failure("Email is required.");

        if (!EmailFormat.IsValid(request.Email.Trim()))
            return Result.Failure("Email format is invalid.");

        if (string.IsNullOrWhiteSpace(request.Username))
            return Result.Failure("Username is required.");

        return PasswordPolicy.Validate(request.TemporaryPassword);
    }

    private static UserListItem ToListItem(User user) =>
        new(user.Id, user.FullName, user.Username, user.Role, user.IsActive);
}
