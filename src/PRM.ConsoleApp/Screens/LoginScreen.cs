using PRM.Contracts.Authentication;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens;

internal sealed class LoginScreen
{
    private const int MaxAttempts = 3;

    private readonly IAuthenticationService _authenticationService;
    private readonly UserSession _session;

    public LoginScreen(IAuthenticationService authenticationService, UserSession session)
    {
        _authenticationService = authenticationService;
        _session = session;
    }

    public async Task<bool> RunAsync()
    {
        ConsoleWriter.ShowHeader("Login");

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            var username = ConsolePrompt.ReadRequired("Username : ");
            var password = ConsolePrompt.ReadPassword("Password : ");

            var result = await _authenticationService.LoginAsync(username, password);
            if (result.IsSuccess)
            {
                _session.Set(result.Value!);
                ConsoleWriter.Success($"Welcome, {result.Value!.FullName}!");
                ConsoleWriter.Pause();
                return true;
            }

            ConsoleWriter.Error(result.Error);
            var remaining = MaxAttempts - attempt;
            if (remaining > 0)
                ConsoleWriter.Warn($"Attempts remaining: {remaining}");
        }

        ConsoleWriter.Error("Too many failed attempts. Returning to start menu.");
        ConsoleWriter.Pause();
        return false;
    }
}
