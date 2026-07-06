using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.Common;
using PRM.Contracts.Timesheets;
using PRM.Server.Authentication;

namespace PRM.Server.Endpoints;

internal static class TimesheetEndpoints
{
    public static IEndpointRouteBuilder MapTimesheetEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/timesheets").RequireAuthorization();

        group.MapPost("/", async (
            SubmitTimesheetRequest body,
            HttpContext http,
            ITimesheetService timesheets) =>
        {
            var userId = http.User.GetUserId();
            if (userId is null) return Results.Unauthorized();

            var result = await timesheets.SubmitAsync(userId.Value, body);
            if (!result.IsSuccess) return Results.BadRequest(new ApiError(result.Error));
            return Results.Created($"/api/timesheets/{result.Value}", new { id = result.Value });
        });

        group.MapGet("/mine", async (HttpContext http, ITimesheetService timesheets) =>
        {
            var userId = http.User.GetUserId();
            if (userId is null) return Results.Unauthorized();

            var result = await timesheets.ListMineAsync(userId.Value);
            return result.ToHttp();
        });

        group.MapGet("/team", async (HttpContext http, ITimesheetService timesheets) =>
        {
            var userId = http.User.GetUserId();
            if (userId is null) return Results.Unauthorized();

            var result = await timesheets.ListForManagerAsync(userId.Value);
            return result.ToHttp();
        }).RequireAuthorization(policy => policy.RequireRole("Manager"));

        return routes;
    }
}
