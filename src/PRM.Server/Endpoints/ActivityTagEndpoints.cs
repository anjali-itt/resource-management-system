using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.ActivityTags;

namespace PRM.Server.Endpoints;

internal static class ActivityTagEndpoints
{
    public static IEndpointRouteBuilder MapActivityTagEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/activity-tags").RequireAuthorization();

        group.MapGet("/", async (IActivityTagService tags) =>
        {
            var result = await tags.ListAsync();
            return result.ToHttp();
        });

        return routes;
    }
}
