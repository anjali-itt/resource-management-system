using PRM.Contracts.Employees;
using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ViewAllEmployeesScreen
{
    private readonly IEmployeeManagementService _employeeManagement;

    public ViewAllEmployeesScreen(IEmployeeManagementService employeeManagement) =>
        _employeeManagement = employeeManagement;

    public async Task RunAsync()
    {
        var filter = new EmployeeFilter();

        while (true)
        {
            ConsoleWriter.ShowHeader("All Employees");
            ShowActiveFilter(filter);

            var listResult = await _employeeManagement.ListAsync(filter);
            if (!listResult.IsSuccess)
            {
                ConsoleWriter.Error(listResult.Error);
                ConsoleWriter.Pause();
                return;
            }

            var items = listResult.Value!;
            PrintTable(items);
            PrintSummary(items);

            ConsoleWriter.WriteLine();
            ConsoleWriter.WriteLine("[F] Filter by Status / Department     [C] Clear filter     [B] Back");

            var choice = ConsolePrompt.ReadString("Enter option: ").Trim().ToUpperInvariant();
            if (choice is "B" or "") return;
            if (choice == "F") filter = AskForFilter(filter);
            else if (choice == "C") filter = new EmployeeFilter();
            else
            {
                ConsoleWriter.Warn("Invalid option.");
                ConsoleWriter.Pause();
            }
        }
    }

    private static void ShowActiveFilter(EmployeeFilter filter)
    {
        if (filter.Status is null && string.IsNullOrWhiteSpace(filter.Department)) return;
        var parts = new List<string>();
        if (filter.Status is not null) parts.Add($"Status={filter.Status}");
        if (!string.IsNullOrWhiteSpace(filter.Department)) parts.Add($"Department={filter.Department}");
        ConsoleWriter.WriteLine($"Filter: {string.Join("  |  ", parts)}");
        ConsoleWriter.WriteLine();
    }

    private static void PrintTable(IReadOnlyList<EmployeeListItem> items)
    {
        ConsoleWriter.WriteLine(EmployeeTableFormatter.Header());
        ConsoleWriter.WriteLine(EmployeeTableFormatter.Separator());

        if (items.Count == 0)
        {
            ConsoleWriter.WriteLine("(no employees match this filter)");
        }
        else
        {
            foreach (var item in items)
                ConsoleWriter.WriteLine(EmployeeTableFormatter.Row(item));
        }

        ConsoleWriter.WriteLine(EmployeeTableFormatter.Separator());
    }

    private static void PrintSummary(IReadOnlyList<EmployeeListItem> items)
    {
        var allocated = items.Count(i => i.IsActive && i.Status == EmployeeStatus.ALLOCATED);
        var bench = items.Count(i => i.IsActive && i.Status == EmployeeStatus.BENCH);
        var inactive = items.Count(i => !i.IsActive);
        ConsoleWriter.WriteLine($"Total: {items.Count}   |   Allocated: {allocated}   |   Bench: {bench}   |   Inactive: {inactive}");
    }

    private static EmployeeFilter AskForFilter(EmployeeFilter current)
    {
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("Filter by:");
        ConsoleWriter.WriteLine("  1. Status");
        ConsoleWriter.WriteLine("  2. Department");
        ConsoleWriter.WriteLine("  3. Both");
        ConsoleWriter.WriteLine("  0. Cancel");

        var choice = ConsolePrompt.ReadInt("Choice: ");
        return choice switch
        {
            1 => current with { Status = PromptStatus() },
            2 => current with { Department = PromptDepartment() },
            3 => current with { Status = PromptStatus(), Department = PromptDepartment() },
            _ => current
        };
    }

    private static EmployeeStatus? PromptStatus()
    {
        while (true)
        {
            var input = ConsolePrompt.ReadInt("Status (1) BENCH  (2) ALLOCATED  (0) Any: ");
            switch (input)
            {
                case 0: return null;
                case 1: return EmployeeStatus.BENCH;
                case 2: return EmployeeStatus.ALLOCATED;
                default: ConsoleWriter.Warn("Invalid choice."); break;
            }
        }
    }

    private static string? PromptDepartment()
    {
        var input = ConsolePrompt.ReadString("Department (leave blank for any): ");
        return string.IsNullOrWhiteSpace(input) ? null : input;
    }
}
