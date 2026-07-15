using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PRM.Contracts.Common;
using PRM.Contracts.Employees;
using PRM.Domain.Enums;
using PRM.Server.Authentication;

namespace PRM.Server.Endpoints;

internal static class EmployeeEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/employees").RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapGet("/", async (
            EmployeeStatus? status,
            string? department,
            IEmployeeManagementService employees) =>
        {
            var result = await employees.ListAsync(new EmployeeFilter(status, department));
            return result.ToHttp();
        });

        group.MapGet("/{employeeId:int}", async (int employeeId, IEmployeeManagementService employees) =>
        {
            var result = await employees.GetByIdAsync(employeeId);
            if (!result.IsSuccess)
                return Results.Json(new ApiError(result.Error), statusCode: StatusCodes.Status404NotFound);
            return Results.Ok(result.Value);
        });

        group.MapPut("/{employeeId:int}", async (
            int employeeId,
            UpdateEmployeeRequest body,
            IEmployeeManagementService employees) =>
        {
            var result = await employees.UpdateAsync(employeeId, body);
            return result.ToHttp();
        });

        group.MapPost("/{employeeId:int}/deactivate", async (int employeeId, IEmployeeManagementService employees) =>
        {
            var result = await employees.DeactivateAsync(employeeId);
            return result.ToHttp();
        });

        group.MapPost("/assign-manager", async (
            AssignManagerRequest body,
            IEmployeeManagementService employees) =>
        {
            var result = await employees.AssignManagerAsync(body.EmployeeUserId, body.ManagerUserId);
            return result.ToHttp();
        });

        routes.MapPost("/api/employees/{employeeId:int}/restore-timesheet-access", async (
            int employeeId,
            HttpContext http,
            IEmployeeManagementService employees) =>
        {
            var userId = http.User.GetUserId();
            if (userId is null) return Results.Unauthorized();

            var isAdmin = http.User.IsInRole("Admin");
            var result = await employees.RestoreTimesheetAccessAsync(employeeId, userId.Value, isAdmin);
            return result.ToHttp();
        }).RequireAuthorization(policy => policy.RequireRole("Manager", "Admin"));

        return routes;
    }
}
