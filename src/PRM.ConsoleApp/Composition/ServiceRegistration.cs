using Microsoft.Extensions.DependencyInjection;
using PRM.Client;
using PRM.ConsoleApp.Screens;
using PRM.ConsoleApp.Screens.Admin;
using PRM.ConsoleApp.Screens.Employee;
using PRM.ConsoleApp.Screens.Manager;
using PRM.ConsoleApp.Session;

namespace PRM.ConsoleApp.Composition;

internal static class ServiceRegistration
{
    public static IServiceCollection AddPrmConsole(
        this IServiceCollection services,
        string serverBaseUrl)
    {
        services.AddPrmClient(serverBaseUrl);

        services.AddSingleton<UserSession>();
        services.AddSingleton<PrmConsoleApplication>();

        services.AddScoped<LoginScreen>();
        services.AddScoped<ChangePasswordScreen>();
        services.AddScoped<AdminMenuScreen>();
        services.AddScoped<ManagerMenuScreen>();
        services.AddScoped<EmployeeMenuScreen>();

        services.AddScoped<ManageUsersMenuScreen>();
        services.AddScoped<CreateUserScreen>();
        services.AddScoped<ViewAllUsersScreen>();
        services.AddScoped<ResetUserPasswordScreen>();
        services.AddScoped<DeactivateUserScreen>();

        services.AddScoped<ManageEmployeesMenuScreen>();
        services.AddScoped<ViewAllEmployeesScreen>();
        services.AddScoped<UpdateEmployeeScreen>();
        services.AddScoped<DeactivateEmployeeScreen>();
        services.AddScoped<AssignManagerScreen>();
        services.AddScoped<ManageEmployeeSkillsScreen>();

        services.AddScoped<ViewAllAllocationsScreen>();

        services.AddScoped<ManageProjectsMenuScreen>();
        services.AddScoped<CreateProjectScreen>();
        services.AddScoped<ViewAllProjectsScreen>();
        services.AddScoped<UpdateProjectScreen>();
        services.AddScoped<ManageMilestonesScreen>();

        services.AddScoped<ResourceDashboardScreen>();
        services.AddScoped<AllocateResourceScreen>();
        services.AddScoped<MyProjectsScreen>();
        services.AddScoped<ReviewTeamTimesheetsScreen>();
        services.AddScoped<RestoreTimesheetAccessScreen>();
        services.AddScoped<AiAssistantMenuScreen>();
        services.AddScoped<RiskSummaryScreen>();
        services.AddScoped<SkillMatcherScreen>();
        services.AddScoped<TeamBuilderScreen>();

        services.AddScoped<SubmitTimesheetScreen>();
        services.AddScoped<MyTimesheetsScreen>();
        services.AddScoped<MyAllocationsScreen>();

        services.AddScoped<SystemConfigScreen>();

        return services;
    }
}
