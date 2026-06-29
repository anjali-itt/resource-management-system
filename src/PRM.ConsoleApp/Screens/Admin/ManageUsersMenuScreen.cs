using Microsoft.Extensions.DependencyInjection;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ManageUsersMenuScreen
{
    private readonly IServiceProvider _serviceProvider;

    public ManageUsersMenuScreen(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleWriter.ShowHeader("Manage Users");
            ConsoleWriter.WriteLine("1. Create User Account");
            ConsoleWriter.WriteLine("2. View All Users");
            ConsoleWriter.WriteLine("3. Reset User Password");
            ConsoleWriter.WriteLine("4. Deactivate User");
            ConsoleWriter.WriteLine("5. Back");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1:
                    await _serviceProvider.GetRequiredService<CreateUserScreen>().RunAsync();
                    break;
                case 2:
                    await _serviceProvider.GetRequiredService<ViewAllUsersScreen>().RunAsync();
                    break;
                case 3:
                    await _serviceProvider.GetRequiredService<ResetUserPasswordScreen>().RunAsync();
                    break;
                case 4:
                    await _serviceProvider.GetRequiredService<DeactivateUserScreen>().RunAsync();
                    break;
                case 5:
                    return;
                default:
                    ConsoleWriter.Warn("Invalid option.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }
}
