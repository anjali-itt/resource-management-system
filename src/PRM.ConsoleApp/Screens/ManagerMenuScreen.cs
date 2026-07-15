using Microsoft.Extensions.DependencyInjection;
using PRM.ConsoleApp.Screens.Manager;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens;

internal sealed class ManagerMenuScreen
{
    private readonly UserSession _session;
    private readonly IServiceProvider _serviceProvider;

    public ManagerMenuScreen(UserSession session, IServiceProvider serviceProvider)
    {
        _session = session;
        _serviceProvider = serviceProvider;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleWriter.ShowHeader("Manager Menu");
            ConsoleWriter.WriteLine($"Welcome, {_session.FullName}   |   {DateTime.Now:dd-MM-yyyy HH:mm}");
            ConsoleWriter.WriteLine();
            ConsoleWriter.WriteLine("1. Resource Dashboard");
            ConsoleWriter.WriteLine("2. Allocate Resource");
            ConsoleWriter.WriteLine("3. My Projects");
            ConsoleWriter.WriteLine("4. Team Timesheets");
            ConsoleWriter.WriteLine("5. AI Assistant");
            ConsoleWriter.WriteLine("6. Restore Timesheet Access");
            ConsoleWriter.WriteLine("7. Logout");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1:
                    await _serviceProvider.GetRequiredService<ResourceDashboardScreen>().RunAsync();
                    break;
                case 2:
                    await _serviceProvider.GetRequiredService<AllocateResourceScreen>().RunAsync();
                    break;
                case 3:
                    await _serviceProvider.GetRequiredService<MyProjectsScreen>().RunAsync();
                    break;
                case 4:
                    await _serviceProvider.GetRequiredService<ReviewTeamTimesheetsScreen>().RunAsync();
                    break;
                case 5:
                    await _serviceProvider.GetRequiredService<AiAssistantMenuScreen>().RunAsync();
                    break;
                case 6:
                    await _serviceProvider.GetRequiredService<RestoreTimesheetAccessScreen>().RunAsync();
                    break;
                case 7:
                    return;
                default:
                    ConsoleWriter.Warn("This option will be implemented in a later phase.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }
}
