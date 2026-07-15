using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.SystemConfig;

namespace PRM.Server.Endpoints;

internal static class SystemConfigEndpoints
{
    public static IEndpointRouteBuilder MapSystemConfigEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/system-config")
            .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapGet("/", async (ISystemConfigService config) =>
        {
            var result = await config.GetAsync();
            return result.ToHttp();
        });

        group.MapPut("/", async (UpdateSystemConfigRequest body, ISystemConfigService config) =>
        {
            var result = await config.UpdateAsync(body);
            return result.ToHttp();
        });

        return routes;
    }
}
