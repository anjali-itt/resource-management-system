using PRM.Contracts.Authentication;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens;

internal sealed class ChangePasswordScreen
{
    private readonly IAuthenticationService _authenticationService;
    private readonly UserSession _session;

    public ChangePasswordScreen(IAuthenticationService authenticationService, UserSession session)
    {
        _authenticationService = authenticationService;
        _session = session;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Change Password");
        ConsoleWriter.WriteLine("You must set a new password to continue.");
        ConsoleWriter.WriteLine($"Rules: at least {PasswordPolicy.MinimumLength} characters, one uppercase letter, one number.");
        ConsoleWriter.WriteLine();

        if (!_session.UserId.HasValue)
        {
            ConsoleWriter.Error("No active session. Returning to start menu.");
            ConsoleWriter.Pause();
            return;
        }

        while (true)
        {
            var newPassword = ConsolePrompt.ReadPassword("New Password     : ");
            var confirm = ConsolePrompt.ReadPassword("Confirm Password : ");

            if (newPassword != confirm)
            {
                ConsoleWriter.Error("Passwords do not match. Try again.");
                continue;
            }

            var result = await _authenticationService.ChangePasswordAsync(_session.UserId.Value, newPassword);
            if (result.IsSuccess)
            {
                _session.MarkPasswordChanged();
                ConsoleWriter.Success("Password updated. Welcome!");
                ConsoleWriter.Pause();
                return;
            }

            ConsoleWriter.Error(result.Error);
        }
    }
}
