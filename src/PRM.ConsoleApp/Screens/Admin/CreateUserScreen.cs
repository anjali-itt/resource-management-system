using PRM.Contracts.Authentication;
using PRM.Contracts.Users;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class CreateUserScreen
{
    private readonly IUserManagementService _userManagement;

    public CreateUserScreen(IUserManagementService userManagement) => _userManagement = userManagement;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Create User Account");
        ConsoleWriter.WriteLine($"Password rules: at least {PasswordPolicy.MinimumLength} chars, one uppercase, one number.");
        ConsoleWriter.WriteLine();

        var fullName = ConsolePrompt.ReadRequired("Full Name         : ");
        var email = ConsolePrompt.ReadRequired("Email             : ");
        var username = ConsolePrompt.ReadRequired("Username          : ");
        var temporaryPassword = ConsolePrompt.ReadRequired("Temporary Password: ");

        var role = RolePrompt.Ask();
        if (role is null)
        {
            ConsoleWriter.Warn("Cancelled.");
            ConsoleWriter.Pause();
            return;
        }

        var request = new CreateUserRequest(fullName, email, username, temporaryPassword, role.Value);
        var result = await _userManagement.CreateAsync(request);

        if (result.IsSuccess)
        {
            ConsoleWriter.Success($"Account created (ID {result.Value}).");
            ConsoleWriter.WriteLine("User must change password on first login.");
        }
        else
        {
            ConsoleWriter.Error(result.Error);
        }

        ConsoleWriter.Pause();
    }
}
