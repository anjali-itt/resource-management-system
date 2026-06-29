using PRM.Contracts.Authentication;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Session;

internal sealed class UserSession
{
    public int? UserId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool RequiresPasswordChange { get; private set; }

    public bool IsAuthenticated => UserId.HasValue;

    public void Set(AuthenticatedUser authenticated)
    {
        UserId = authenticated.UserId;
        FullName = authenticated.FullName;
        Role = authenticated.Role;
        RequiresPasswordChange = authenticated.ForcePasswordChange;
    }

    public void MarkPasswordChanged() => RequiresPasswordChange = false;

    public void Clear()
    {
        UserId = null;
        FullName = string.Empty;
        Role = default;
        RequiresPasswordChange = false;
    }
}
