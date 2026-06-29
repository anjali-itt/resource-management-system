using PRM.Contracts.Authentication;
using PRM.Contracts.Users;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ResetUserPasswordScreen
{
    private readonly IUserManagementService _userManagement;

    public ResetUserPasswordScreen(IUserManagementService userManagement) => _userManagement = userManagement;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Reset User Password");
        ConsoleWriter.WriteLine($"Password rules: at least {PasswordPolicy.MinimumLength} chars, one uppercase, one number.");
        ConsoleWriter.WriteLine();

        var input = ConsolePrompt.ReadRequired("Enter Username or User ID: ");
        var findResult = await _userManagement.FindAsync(input);
        if (!findResult.IsSuccess)
        {
            ConsoleWriter.Error(findResult.Error);
            ConsoleWriter.Pause();
            return;
        }

        var target = findResult.Value!;
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"User found: {target.FullName} ({target.Role.ToString().ToUpperInvariant()})");
        ConsoleWriter.WriteLine();

        var newPassword = ConsolePrompt.ReadRequired("New Temporary Password: ");

        var resetResult = await _userManagement.ResetPasswordAsync(target.Id, newPassword);
        if (resetResult.IsSuccess)
        {
            ConsoleWriter.Success("Password reset. User will be prompted to change it on next login.");
        }
        else
        {
            ConsoleWriter.Error(resetResult.Error);
        }
        ConsoleWriter.Pause();
    }
}
