using Microsoft.Extensions.DependencyInjection;
using PRM.Client.Allocations;
using PRM.Client.Authentication;
using PRM.Client.Employees;
using PRM.Client.Projects;
using PRM.Client.Timesheets;
using PRM.Client.Users;
using PRM.Contracts.Allocations;
using PRM.Contracts.Authentication;
using PRM.Contracts.Employees;
using PRM.Contracts.Employees.Skills;
using PRM.Contracts.Projects;
using PRM.Contracts.Projects.Milestones;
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

        return services;
    }
}
