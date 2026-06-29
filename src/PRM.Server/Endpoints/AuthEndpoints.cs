using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.Authentication;
using PRM.Contracts.Common;
using PRM.Server.Authentication;

namespace PRM.Server.Endpoints;

internal static class AuthEndpoints
{
    public sealed record LoginRequest(string Username, string Password);
    public sealed record ChangePasswordRequest(string NewPassword);

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/auth");

        group.MapPost("/login", async (
            LoginRequest body,
            IAuthenticationService auth,
            JwtTokenGenerator tokens) =>
        {
            var result = await auth.LoginAsync(body.Username, body.Password);
            if (!result.IsSuccess)
                return Results.Json(new ApiError(result.Error), statusCode: StatusCodes.Status401Unauthorized);

            var token = tokens.Generate(result.Value!);
            return Results.Ok(new LoginResponse(token, result.Value!));
        });

        group.MapPost("/change-password", async (
            ChangePasswordRequest body,
            HttpContext http,
            IAuthenticationService auth) =>
        {
            var userId = http.User.GetUserId();
            if (userId is null) return Results.Unauthorized();

            var result = await auth.ChangePasswordAsync(userId.Value, body.NewPassword);
            return result.ToHttp();
        }).RequireAuthorization();

        return routes;
    }
}
