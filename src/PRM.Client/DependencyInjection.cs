using Microsoft.Extensions.DependencyInjection;
using PRM.Client.ActivityTags;
using PRM.Client.Ai;
using PRM.Client.Allocations;
using PRM.Client.Authentication;
using PRM.Client.Employees;
using PRM.Client.Projects;
using PRM.Client.SystemConfig;
using PRM.Client.Timesheets;
using PRM.Client.Users;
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

namespace PRM.Client;

public static class DependencyInjection
{
    public static IServiceCollection AddPrmClient(this IServiceCollection services, string baseUrl)
    {
        services.AddSingleton<ITokenStore, InMemoryTokenStore>();
        services.AddTransient<BearerTokenHandler>();

        services.AddHttpClient<IAuthenticationService, AuthenticationApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IUserManagementService, UserManagementApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IEmployeeManagementService, EmployeeManagementApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IEmployeeSkillService, EmployeeSkillApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IProjectManagementService, ProjectManagementApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IMilestoneService, MilestoneApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IAllocationService, AllocationApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<ITimesheetService, TimesheetApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<ISystemConfigService, SystemConfigApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IActivityTagService, ActivityTagApiClient>(client =>
            client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IAiRiskSummaryService, AiRiskSummaryApiClient>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(60);
        }).AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IAiSkillMatcherService, AiSkillMatcherApiClient>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(60);
        }).AddHttpMessageHandler<BearerTokenHandler>();

        services.AddHttpClient<IAiTeamBuilderService, AiTeamBuilderApiClient>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(60);
        }).AddHttpMessageHandler<BearerTokenHandler>();

        return services;
    }
}
