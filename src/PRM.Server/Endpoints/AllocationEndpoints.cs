using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.Allocations;
using PRM.Contracts.Common;
using PRM.Server.Authentication;

namespace PRM.Server.Endpoints;

internal static class AllocationEndpoints
{
    public static IEndpointRouteBuilder MapAllocationEndpoints(this IEndpointRouteBuilder routes)
    {
        var managerGroup = routes.MapGroup("/api/allocations")
            .RequireAuthorization(policy => policy.RequireRole("Manager"));

        managerGroup.MapPost("/", async (
            CreateAllocationRequest body,
            HttpContext http,
            IAllocationService allocations) =>
        {
            var managerUserId = http.User.GetUserId();
            if (managerUserId is null) return Results.Unauthorized();

            var result = await allocations.CreateAsync(managerUserId.Value, body);
            if (!result.IsSuccess) return Results.BadRequest(new ApiError(result.Error));
            return Results.Created($"/api/allocations/{result.Value}", new { id = result.Value });
        });

        routes.MapGet("/api/allocations", async (IAllocationService allocations) =>
        {
            var result = await allocations.ListAllAsync();
            return result.ToHttp();
        }).RequireAuthorization(policy => policy.RequireRole("Admin"));

        routes.MapGet("/api/dashboard/resources", async (IAllocationService allocations) =>
        {
            var result = await allocations.GetResourceDashboardAsync();
            return result.ToHttp();
        }).RequireAuthorization(policy => policy.RequireRole("Manager", "Admin"));

        routes.MapGet("/api/me/allocations", async (HttpContext http, IAllocationService allocations) =>
        {
            var userId = http.User.GetUserId();
            if (userId is null) return Results.Unauthorized();

            var result = await allocations.ListMyAllocationsAsync(userId.Value);
            return result.ToHttp();
        }).RequireAuthorization();

        return routes;
    }
}
