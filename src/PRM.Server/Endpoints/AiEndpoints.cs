using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.Ai;
using PRM.Contracts.Common;
using PRM.Server.Authentication;

namespace PRM.Server.Endpoints;

internal static class AiEndpoints
{
    public static IEndpointRouteBuilder MapAiEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/ai")
            .RequireAuthorization(policy => policy.RequireRole("Manager", "Admin"));

        group.MapPost("/projects/{projectId:int}/risk-summary", async (
            int projectId,
            HttpContext http,
            IAiRiskSummaryService service) =>
        {
            var userId = http.User.GetUserId();
            if (userId is null) return Results.Unauthorized();

            var isAdmin = http.User.IsInRole("Admin");
            var result = await service.GenerateAsync(projectId, userId.Value, isAdmin);
            if (!result.IsSuccess)
                return Results.Json(new ApiError(result.Error), statusCode: StatusCodes.Status400BadRequest);
            return Results.Ok(result.Value);
        });

        group.MapPost("/skill-matcher", async (
            SkillMatchRequest body,
            IAiSkillMatcherService service) =>
        {
            var result = await service.MatchAsync(body);
            if (!result.IsSuccess)
                return Results.Json(new ApiError(result.Error), statusCode: StatusCodes.Status400BadRequest);
            return Results.Ok(result.Value);
        });

        group.MapPost("/team-builder", async (
            TeamBuilderRequest body,
            IAiTeamBuilderService service) =>
        {
            var result = await service.BuildAsync(body);
            if (!result.IsSuccess)
                return Results.Json(new ApiError(result.Error), statusCode: StatusCodes.Status400BadRequest);
            return Results.Ok(result.Value);
        });

        return routes;
    }
}
