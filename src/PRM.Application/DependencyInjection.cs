using Microsoft.Extensions.DependencyInjection;
using PRM.Application.ActivityTags;
using PRM.Application.Ai;
using PRM.Application.Allocations;
using PRM.Application.Authentication;
using PRM.Application.BackgroundJobs;
using PRM.Application.Email;
using PRM.Application.Employees;
using PRM.Application.Employees.Skills;
using PRM.Application.Projects;
using PRM.Application.Projects.Health;
using PRM.Application.Projects.Milestones;
using PRM.Application.SystemConfig;
using PRM.Application.Timesheets;
using PRM.Application.Users;
using PRM.Contracts.ActivityTags;
using PRM.Contracts.Ai;
using PRM.Contracts.Allocations;
using PRM.Contracts.Authentication;
using PRM.Contracts.Employees;
using PRM.Contracts.Employees.Skills;
using PRM.Contracts.Projects;
using PRM.Contracts.Projects.Milestones;
using PRM.Contracts.SystemConfig;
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
        services.AddScoped<IActivityTagService, ActivityTagService>();
        services.AddScoped<ISystemConfigService, SystemConfigService>();
        services.AddScoped<IProjectHealthService, ProjectHealthService>();

        services.AddScoped<IBackgroundJob, EmployeeStatusJob>();
        services.AddScoped<IBackgroundJob, ProjectHealthJob>();
        services.AddScoped<IBackgroundJob, MissedTimesheetJob>();

        services.AddScoped<IAiRiskSummaryService, AiRiskSummaryService>();
        services.AddScoped<IAiSkillMatcherService, AiSkillMatcherService>();
        services.AddScoped<IAiTeamBuilderService, AiTeamBuilderService>();

        services.AddScoped<IAtRiskEmailNotifier, AtRiskEmailNotifier>();

        return services;
    }
}
