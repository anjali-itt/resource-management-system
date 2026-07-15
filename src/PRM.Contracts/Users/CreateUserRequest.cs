using PRM.Domain.Enums;

namespace PRM.Contracts.Users;

public sealed record CreateUserRequest(
    string FullName,
    string Email,
    string Username,
    string TemporaryPassword,
    UserRole Role);
