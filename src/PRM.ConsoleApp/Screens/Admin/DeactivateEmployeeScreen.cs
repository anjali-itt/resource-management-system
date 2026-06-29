using PRM.Contracts.Employees;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class DeactivateEmployeeScreen
{
    private readonly IEmployeeManagementService _employeeManagement;

    public DeactivateEmployeeScreen(IEmployeeManagementService employeeManagement) =>
        _employeeManagement = employeeManagement;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Deactivate Employee");

        var employeeId = ConsolePrompt.ReadInt("Enter Employee ID: ");
        var lookup = await _employeeManagement.GetByIdAsync(employeeId);
        if (!lookup.IsSuccess)
        {
            ConsoleWriter.Error(lookup.Error);
            ConsoleWriter.Pause();
            return;
        }

        var employee = lookup.Value!;
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"-- {employee.FullName} --");
        ConsoleWriter.WriteLine($"Department : {DisplayOrUnset(employee.Department)}");
        ConsoleWriter.WriteLine($"Status     : {employee.Status} ({(employee.IsActive ? "Active" : "Inactive")})");
        ConsoleWriter.WriteLine();

        if (!employee.IsActive)
        {
            ConsoleWriter.Warn("Employee is already inactive.");
            ConsoleWriter.Pause();
            return;
        }

        ConsoleWriter.WriteLine("Deactivating will:");
        ConsoleWriter.WriteLine("  - Set the employee's profile to inactive");
        ConsoleWriter.WriteLine("  - Block their user account from logging in");
        ConsoleWriter.WriteLine("  - Preserve all historical data (allocations, timesheets)");
        ConsoleWriter.WriteLine();

        var confirm = ConsolePrompt.ReadString($"Deactivate {employee.FullName}? [Y] Yes  [B] Cancel: ")
            .Trim().ToUpperInvariant();
        if (confirm != "Y")
        {
            ConsoleWriter.Warn("Cancelled.");
            ConsoleWriter.Pause();
            return;
        }

        var result = await _employeeManagement.DeactivateAsync(employee.Id);
        if (result.IsSuccess)
            ConsoleWriter.Success("Employee deactivated.");
        else
            ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }

    private static string DisplayOrUnset(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "(unset)" : value;
}
