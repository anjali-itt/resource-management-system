using Microsoft.Extensions.DependencyInjection;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ManageProjectsMenuScreen
{
    private readonly IServiceProvider _serviceProvider;

    public ManageProjectsMenuScreen(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleWriter.ShowHeader("Manage Projects");
            ConsoleWriter.WriteLine("1. Create Project");
            ConsoleWriter.WriteLine("2. View All Projects");
            ConsoleWriter.WriteLine("3. Update Project Details");
            ConsoleWriter.WriteLine("4. Manage Milestones");
            ConsoleWriter.WriteLine("5. Back");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1: await _serviceProvider.GetRequiredService<CreateProjectScreen>().RunAsync(); break;
                case 2: await _serviceProvider.GetRequiredService<ViewAllProjectsScreen>().RunAsync(); break;
                case 3: await _serviceProvider.GetRequiredService<UpdateProjectScreen>().RunAsync(); break;
                case 4: await _serviceProvider.GetRequiredService<ManageMilestonesScreen>().RunAsync(); break;
                case 5: return;
                default:
                    ConsoleWriter.Warn("Invalid option.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }
}
