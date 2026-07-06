using Microsoft.Extensions.DependencyInjection;
using PRM.ConsoleApp.Screens.Employee;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens;

internal sealed class EmployeeMenuScreen
{
    private readonly UserSession _session;
    private readonly IServiceProvider _serviceProvider;

    public EmployeeMenuScreen(UserSession session, IServiceProvider serviceProvider)
    {
        _session = session;
        _serviceProvider = serviceProvider;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleWriter.ShowHeader("Employee Menu");
            ConsoleWriter.WriteLine($"Welcome, {_session.FullName}   |   {DateTime.Now:dd-MM-yyyy HH:mm}");
            ConsoleWriter.WriteLine();
            ConsoleWriter.WriteLine("1. Submit Timesheet");
            ConsoleWriter.WriteLine("2. View My Timesheets");
            ConsoleWriter.WriteLine("3. View My Allocations");
            ConsoleWriter.WriteLine("4. Logout");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1:
                    await _serviceProvider.GetRequiredService<SubmitTimesheetScreen>().RunAsync();
                    break;
                case 2:
                    await _serviceProvider.GetRequiredService<MyTimesheetsScreen>().RunAsync();
                    break;
                case 3:
                    await _serviceProvider.GetRequiredService<MyAllocationsScreen>().RunAsync();
                    break;
                case 4:
                    return;
                default:
                    ConsoleWriter.Warn("This option will be implemented in a later phase.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }
}
