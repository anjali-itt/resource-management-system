using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.Common;
using PRM.Contracts.Projects;
using PRM.Server.Authentication;

namespace PRM.Server.Endpoints;

internal static class ProjectEndpoints
{
    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder routes)
    {
        var adminGroup = routes.MapGroup("/api/projects").RequireAuthorization(policy => policy.RequireRole("Admin"));

        adminGroup.MapPost("/", async (CreateProjectRequest body, IProjectManagementService projects) =>
        {
            var result = await projects.CreateAsync(body);
            if (!result.IsSuccess) return Results.BadRequest(new ApiError(result.Error));
            return Results.Created($"/api/projects/{result.Value}", new { id = result.Value });
        });

        adminGroup.MapGet("/", async (IProjectManagementService projects) =>
        {
            var result = await projects.ListAsync();
            return result.ToHttp();
        });

        adminGroup.MapPut("/{projectId:int}", async (
            int projectId,
            UpdateProjectRequest body,
            IProjectManagementService projects) =>
        {
            var result = await projects.UpdateAsync(projectId, body);
            return result.ToHttp();
        });

        routes.MapGet("/api/projects/mine", async (HttpContext http, IProjectManagementService projects) =>
        {
            var userId = http.User.GetUserId();
            if (userId is null) return Results.Unauthorized();

            var result = await projects.ListForManagerAsync(userId.Value);
            return result.ToHttp();
        }).RequireAuthorization(policy => policy.RequireRole("Manager"));

        routes.MapGet("/api/projects/{projectId:int}", async (int projectId, IProjectManagementService projects) =>
        {
            var result = await projects.GetByIdAsync(projectId);
            if (!result.IsSuccess)
                return Results.Json(new ApiError(result.Error), statusCode: StatusCodes.Status404NotFound);
            return Results.Ok(result.Value);
        }).RequireAuthorization(policy => policy.RequireRole("Admin", "Manager"));

        return routes;
    }
}
