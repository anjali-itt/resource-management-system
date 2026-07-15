using PRM.Contracts.Employees;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class UpdateEmployeeScreen
{
    private readonly IEmployeeManagementService _employeeManagement;

    public UpdateEmployeeScreen(IEmployeeManagementService employeeManagement) =>
        _employeeManagement = employeeManagement;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Update Employee");

        var employeeId = ConsolePrompt.ReadInt("Enter Employee ID: ");
        var lookup = await _employeeManagement.GetByIdAsync(employeeId);
        if (!lookup.IsSuccess)
        {
            ConsoleWriter.Error(lookup.Error);
            ConsoleWriter.Pause();
            return;
        }

        var current = lookup.Value!;
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"-- {current.FullName} (User: {current.Username}) --");
        ConsoleWriter.WriteLine("Press Enter to keep the current value.");
        ConsoleWriter.WriteLine();

        var department = ConsolePrompt.ReadStringWithDefault("Department  ", current.Department);
        var designation = ConsolePrompt.ReadStringWithDefault("Designation ", current.Designation);

        var result = await _employeeManagement.UpdateAsync(
            current.Id,
            new UpdateEmployeeRequest(department, designation));

        if (result.IsSuccess)
            ConsoleWriter.Success("Employee updated.");
        else
            ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }
}
