using Microsoft.Extensions.DependencyInjection;
using PRM.ConsoleApp.Screens;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp;

internal sealed class PrmConsoleApplication
{
    private readonly UserSession _session;
    private readonly IServiceScopeFactory _scopeFactory;

    public PrmConsoleApplication(UserSession session, IServiceScopeFactory scopeFactory)
    {
        _session = session;
        _scopeFactory = scopeFactory;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            if (!PromptForLoginOrExit())
                return;

            using var scope = _scopeFactory.CreateScope();
            var serviceProvider = scope.ServiceProvider;

            var loginSucceeded = await serviceProvider
                .GetRequiredService<LoginScreen>()
                .RunAsync();

            if (!loginSucceeded)
                continue;

            if (_session.RequiresPasswordChange)
            {
                await serviceProvider
                    .GetRequiredService<ChangePasswordScreen>()
                    .RunAsync();
            }

            await RouteToRoleMenuAsync(serviceProvider);
            _session.Clear();
        }
    }

    private static bool PromptForLoginOrExit()
    {
        while (true)
        {
            ConsoleWriter.ShowAppBanner();
            ConsoleWriter.WriteLine("1. Login");
            ConsoleWriter.WriteLine("2. Exit");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1: return true;
                case 2: return false;
                default:
                    ConsoleWriter.Warn("Invalid option. Choose 1 or 2.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }

    private Task RouteToRoleMenuAsync(IServiceProvider serviceProvider) => _session.Role switch
    {
        UserRole.Admin    => serviceProvider.GetRequiredService<AdminMenuScreen>().RunAsync(),
        UserRole.Manager  => serviceProvider.GetRequiredService<ManagerMenuScreen>().RunAsync(),
        UserRole.Employee => serviceProvider.GetRequiredService<EmployeeMenuScreen>().RunAsync(),
        _                 => Task.CompletedTask
    };
}
