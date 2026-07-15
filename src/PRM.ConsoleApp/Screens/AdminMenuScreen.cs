using Microsoft.Extensions.DependencyInjection;
using PRM.ConsoleApp.Screens.Admin;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens;

internal sealed class AdminMenuScreen
{
    private readonly UserSession _session;
    private readonly IServiceProvider _serviceProvider;

    public AdminMenuScreen(UserSession session, IServiceProvider serviceProvider)
    {
        _session = session;
        _serviceProvider = serviceProvider;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleWriter.ShowHeader("Admin Panel");
            ConsoleWriter.WriteLine($"Welcome, {_session.FullName}   |   {DateTime.Now:dd-MM-yyyy HH:mm}");
            ConsoleWriter.WriteLine();
            ConsoleWriter.WriteLine("1. Manage Employees");
            ConsoleWriter.WriteLine("2. Manage Projects");
            ConsoleWriter.WriteLine("3. View All Allocations");
            ConsoleWriter.WriteLine("4. Manage Users");
            ConsoleWriter.WriteLine("5. System Configuration");
            ConsoleWriter.WriteLine("6. Logout");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1:
                    await _serviceProvider.GetRequiredService<ManageEmployeesMenuScreen>().RunAsync();
                    break;
                case 2:
                    await _serviceProvider.GetRequiredService<ManageProjectsMenuScreen>().RunAsync();
                    break;
                case 3:
                    await _serviceProvider.GetRequiredService<ViewAllAllocationsScreen>().RunAsync();
                    break;
                case 4:
                    await _serviceProvider.GetRequiredService<ManageUsersMenuScreen>().RunAsync();
                    break;
                case 5:
                    await _serviceProvider.GetRequiredService<SystemConfigScreen>().RunAsync();
                    break;
                case 6:
                    return;
                default:
                    ConsoleWriter.Warn("This option will be implemented in a later phase.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }
}
