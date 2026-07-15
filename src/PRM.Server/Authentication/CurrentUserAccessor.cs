using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace PRM.Server.Authentication;

public static class CurrentUserAccessor
{
    public static int? GetUserId(this ClaimsPrincipal principal)
    {
        var subject = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                      ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(subject, out var userId) ? userId : null;
    }
}
