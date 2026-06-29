using Microsoft.Extensions.DependencyInjection;
using PRM.Application.Allocations;
using PRM.Application.Authentication;
using PRM.Application.Employees;
using PRM.Application.Employees.Skills;
using PRM.Application.Projects;
using PRM.Application.Projects.Milestones;
using PRM.Application.Timesheets;
using PRM.Application.Users;
using PRM.Contracts.Allocations;
using PRM.Contracts.Authentication;
using PRM.Contracts.Employees;
using PRM.Contracts.Employees.Skills;
using PRM.Contracts.Projects;
using PRM.Contracts.Projects.Milestones;
using PRM.Contracts.Timesheets;
using PRM.Contracts.Users;

namespace PRM.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<IEmployeeManagementService, EmployeeManagementService>();
        services.AddScoped<IEmployeeSkillService, EmployeeSkillManagementService>();
        services.AddScoped<IProjectManagementService, ProjectManagementService>();
        services.AddScoped<IMilestoneService, MilestoneManagementService>();
        services.AddScoped<IAllocationService, AllocationManagementService>();
        services.AddScoped<ITimesheetService, TimesheetManagementService>();
        return services;
    }
}
