using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.Common;
using PRM.Contracts.Users;

namespace PRM.Server.Endpoints;

internal static class UserEndpoints
{
    public sealed record ResetPasswordBody(string NewPassword);

    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/users").RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapPost("/", async (CreateUserRequest body, IUserManagementService users) =>
        {
            var result = await users.CreateAsync(body);
            if (!result.IsSuccess) return Results.BadRequest(new ApiError(result.Error));
            return Results.Created($"/api/users/{result.Value}", new { id = result.Value });
        });

        group.MapGet("/", async (IUserManagementService users) =>
        {
            var result = await users.ListAsync();
            return result.ToHttp();
        });

        group.MapGet("/lookup", async (string usernameOrId, IUserManagementService users) =>
        {
            var result = await users.FindAsync(usernameOrId);
            if (!result.IsSuccess)
                return Results.Json(new ApiError(result.Error), statusCode: StatusCodes.Status404NotFound);
            return Results.Ok(result.Value);
        });

        group.MapPost("/{userId:int}/reset-password", async (
            int userId,
            ResetPasswordBody body,
            IUserManagementService users) =>
        {
            var result = await users.ResetPasswordAsync(userId, body.NewPassword);
            return result.ToHttp();
        });

        group.MapPost("/{userId:int}/deactivate", async (int userId, IUserManagementService users) =>
        {
            var result = await users.DeactivateAsync(userId);
            return result.ToHttp();
        });

        group.MapPost("/{userId:int}/reactivate", async (int userId, IUserManagementService users) =>
        {
            var result = await users.ReactivateAsync(userId);
            return result.ToHttp();
        });

        return routes;
    }
}
