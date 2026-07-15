using PRM.Contracts.Employees;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Manager;

internal sealed class RestoreTimesheetAccessScreen
{
    private readonly IEmployeeManagementService _employees;
    private readonly UserSession _session;

    public RestoreTimesheetAccessScreen(IEmployeeManagementService employees, UserSession session)
    {
        _employees = employees;
        _session = session;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Restore Timesheet Access");

        if (_session.UserId is null)
        {
            ConsoleWriter.Error("Not signed in.");
            ConsoleWriter.Pause();
            return;
        }

        var employeeId = ConsolePrompt.ReadInt("Enter Employee ID: ");
        var result = await _employees.RestoreTimesheetAccessAsync(employeeId, _session.UserId.Value, isAdmin: false);

        ConsoleWriter.WriteLine();
        if (result.IsSuccess)
            ConsoleWriter.Success("Timesheet submission access restored.");
        else
            ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }
}
