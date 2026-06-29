using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.Common;
using PRM.Contracts.Employees.Skills;

namespace PRM.Server.Endpoints;

internal static class EmployeeSkillEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeSkillEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes
            .MapGroup("/api/employees/{employeeId:int}/skills")
            .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapGet("/", async (int employeeId, IEmployeeSkillService skills) =>
        {
            var result = await skills.ListForEmployeeAsync(employeeId);
            if (!result.IsSuccess)
                return Results.Json(new ApiError(result.Error), statusCode: StatusCodes.Status404NotFound);
            return Results.Ok(result.Value);
        });

        group.MapPost("/", async (int employeeId, AddSkillRequest body, IEmployeeSkillService skills) =>
        {
            var result = await skills.AddAsync(employeeId, body);
            return result.ToHttp();
        });

        group.MapPut("/{skillId:int}", async (
            int employeeId,
            int skillId,
            UpdateProficiencyRequest body,
            IEmployeeSkillService skills) =>
        {
            var result = await skills.UpdateProficiencyAsync(employeeId, skillId, body);
            return result.ToHttp();
        });

        group.MapDelete("/{skillId:int}", async (int employeeId, int skillId, IEmployeeSkillService skills) =>
        {
            var result = await skills.RemoveAsync(employeeId, skillId);
            return result.ToHttp();
        });

        return routes;
    }
}
