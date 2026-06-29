using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.Common;
using PRM.Contracts.Projects.Milestones;

namespace PRM.Server.Endpoints;

internal static class MilestoneEndpoints
{
    public static IEndpointRouteBuilder MapMilestoneEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes
            .MapGroup("/api/projects/{projectId:int}/milestones")
            .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapGet("/", async (int projectId, IMilestoneService milestones) =>
        {
            var result = await milestones.ListForProjectAsync(projectId);
            if (!result.IsSuccess)
                return Results.Json(new ApiError(result.Error), statusCode: StatusCodes.Status404NotFound);
            return Results.Ok(result.Value);
        });

        group.MapPost("/", async (int projectId, AddMilestoneRequest body, IMilestoneService milestones) =>
        {
            var result = await milestones.AddAsync(projectId, body);
            return result.ToHttp();
        });

        group.MapPut("/{milestoneId:int}/status", async (
            int projectId,
            int milestoneId,
            UpdateMilestoneStatusRequest body,
            IMilestoneService milestones) =>
        {
            var result = await milestones.UpdateStatusAsync(projectId, milestoneId, body);
            return result.ToHttp();
        });

        return routes;
    }
}
