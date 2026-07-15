using PRM.Contracts.Users;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ViewAllUsersScreen
{
    private readonly IUserManagementService _userManagement;

    public ViewAllUsersScreen(IUserManagementService userManagement) => _userManagement = userManagement;

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleWriter.ShowHeader("All Users");

            var listResult = await _userManagement.ListAsync();
            if (!listResult.IsSuccess)
            {
                ConsoleWriter.Error(listResult.Error);
                ConsoleWriter.Pause();
                return;
            }

            var users = listResult.Value!;
            PrintTable(users);

            var activeCount = users.Count(u => u.IsActive);
            var inactiveCount = users.Count - activeCount;
            ConsoleWriter.WriteLine($"Total: {users.Count}   |   Active: {activeCount}   |   Inactive: {inactiveCount}");
            ConsoleWriter.WriteLine();
            ConsoleWriter.WriteLine("[R] Reactivate a user     [B] Back");

            var choice = ConsolePrompt.ReadString("Enter option: ").Trim().ToUpperInvariant();
            if (choice == "B" || choice.Length == 0) return;
            if (choice == "R")
            {
                await ReactivateFlowAsync(users);
                continue;
            }
            ConsoleWriter.Warn("Invalid option.");
            ConsoleWriter.Pause();
        }
    }

    private static void PrintTable(IReadOnlyList<UserListItem> users)
    {
        ConsoleWriter.WriteLine(UserTableFormatter.Header());
        ConsoleWriter.WriteLine(UserTableFormatter.Separator());

        if (users.Count == 0)
        {
            ConsoleWriter.WriteLine("(no users)");
        }
        else
        {
            foreach (var user in users)
                ConsoleWriter.WriteLine(UserTableFormatter.Row(user));
        }

        ConsoleWriter.WriteLine(UserTableFormatter.Separator());
    }

    private async Task ReactivateFlowAsync(IReadOnlyList<UserListItem> users)
    {
        var idInput = ConsolePrompt.ReadInt("Enter User ID to reactivate: ");
        var target = users.FirstOrDefault(u => u.Id == idInput);

        if (target is null)
        {
            ConsoleWriter.Error($"No user with ID {idInput} in this list.");
            ConsoleWriter.Pause();
            return;
        }

        if (target.IsActive)
        {
            ConsoleWriter.Warn($"{target.FullName} is already active.");
            ConsoleWriter.Pause();
            return;
        }

        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"User: {target.FullName} ({target.Role.ToString().ToUpperInvariant()})  — currently Inactive");
        var confirm = ConsolePrompt.ReadString("Reactivate this account? [Y] Yes  [B] Cancel: ").Trim().ToUpperInvariant();
        if (confirm != "Y")
        {
            ConsoleWriter.Warn("Cancelled.");
            ConsoleWriter.Pause();
            return;
        }

        var result = await _userManagement.ReactivateAsync(target.Id);
        if (result.IsSuccess)
        {
            ConsoleWriter.Success($"Account reactivated. {target.FullName} can now log in.");
            ConsoleWriter.WriteLine("Note: Previous allocations are NOT restored. Admin must re-allocate manually if needed.");
        }
        else
        {
            ConsoleWriter.Error(result.Error);
        }
        ConsoleWriter.Pause();
    }
}
