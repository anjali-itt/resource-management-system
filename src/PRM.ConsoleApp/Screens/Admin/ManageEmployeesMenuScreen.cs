using Microsoft.Extensions.DependencyInjection;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ManageEmployeesMenuScreen
{
    private readonly IServiceProvider _serviceProvider;

    public ManageEmployeesMenuScreen(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleWriter.ShowHeader("Manage Employees");
            ConsoleWriter.WriteLine("1. View All Employees");
            ConsoleWriter.WriteLine("2. Update Employee");
            ConsoleWriter.WriteLine("3. Deactivate Employee");
            ConsoleWriter.WriteLine("4. Manage Employee Skills");
            ConsoleWriter.WriteLine("5. Assign Manager");
            ConsoleWriter.WriteLine("6. Back");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1:
                    await _serviceProvider.GetRequiredService<ViewAllEmployeesScreen>().RunAsync();
                    break;
                case 2:
                    await _serviceProvider.GetRequiredService<UpdateEmployeeScreen>().RunAsync();
                    break;
                case 3:
                    await _serviceProvider.GetRequiredService<DeactivateEmployeeScreen>().RunAsync();
                    break;
                case 4:
                    await _serviceProvider.GetRequiredService<ManageEmployeeSkillsScreen>().RunAsync();
                    break;
                case 5:
                    await _serviceProvider.GetRequiredService<AssignManagerScreen>().RunAsync();
                    break;
                case 6:
                    return;
                default:
                    ConsoleWriter.Warn("Invalid option.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }
}
