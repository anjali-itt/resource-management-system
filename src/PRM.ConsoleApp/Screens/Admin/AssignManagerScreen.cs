using PRM.Contracts.Employees;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class AssignManagerScreen
{
    private readonly IEmployeeManagementService _employeeManagement;

    public AssignManagerScreen(IEmployeeManagementService employeeManagement) =>
        _employeeManagement = employeeManagement;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Assign Manager");
        ConsoleWriter.WriteLine("Enter the User IDs (from Manage Users -> View All Users).");
        ConsoleWriter.WriteLine();

        var employeeUserId = ConsolePrompt.ReadInt("Employee User ID : ");
        var managerUserId = ConsolePrompt.ReadInt("Manager User ID  : ");

        var result = await _employeeManagement.AssignManagerAsync(employeeUserId, managerUserId);
        if (result.IsSuccess)
            ConsoleWriter.Success("Manager assigned.");
        else
            ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }
}
