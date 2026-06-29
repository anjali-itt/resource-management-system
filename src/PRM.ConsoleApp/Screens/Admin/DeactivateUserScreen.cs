using PRM.Contracts.Users;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class DeactivateUserScreen
{
    private readonly IUserManagementService _userManagement;

    public DeactivateUserScreen(IUserManagementService userManagement) => _userManagement = userManagement;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Deactivate User");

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
        ConsoleWriter.WriteLine($"Status     : {(target.IsActive ? "Active" : "Inactive")}");
        ConsoleWriter.WriteLine();

        if (!target.IsActive)
        {
            ConsoleWriter.Warn("This account is already inactive.");
            ConsoleWriter.Pause();
            return;
        }

        ConsoleWriter.WriteLine("Are you sure you want to deactivate this account?");
        ConsoleWriter.WriteLine("Deactivated users cannot log in. Their data is preserved.");
        var confirm = ConsolePrompt.ReadString("[Y] Yes, Deactivate     [B] Back: ").Trim().ToUpperInvariant();

        if (confirm != "Y")
        {
            ConsoleWriter.Warn("Cancelled.");
            ConsoleWriter.Pause();
            return;
        }

        var result = await _userManagement.DeactivateAsync(target.Id);
        if (result.IsSuccess)
            ConsoleWriter.Success("User deactivated.");
        else
            ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }
}
