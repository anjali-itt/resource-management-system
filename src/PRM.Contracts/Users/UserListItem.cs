using PRM.Domain.Enums;

namespace PRM.Contracts.Users;

public sealed record UserListItem(
    int Id,
    string FullName,
    string Username,
    UserRole Role,
    bool IsActive);
