using PRM.Domain.Enums;

namespace PRM.Contracts.Authentication;

public sealed record AuthenticatedUser(
    int UserId,
    string FullName,
    UserRole Role,
    bool ForcePasswordChange);
