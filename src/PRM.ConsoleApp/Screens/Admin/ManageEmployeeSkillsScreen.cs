using PRM.Contracts.Employees;
using PRM.Contracts.Employees.Skills;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ManageEmployeeSkillsScreen
{
    private readonly IEmployeeManagementService _employees;
    private readonly IEmployeeSkillService _skills;

    public ManageEmployeeSkillsScreen(
        IEmployeeManagementService employees,
        IEmployeeSkillService skills)
    {
        _employees = employees;
        _skills = skills;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Manage Employee Skills");
        var employeeId = ConsolePrompt.ReadInt("Enter Employee ID: ");

        var employeeResult = await _employees.GetByIdAsync(employeeId);
        if (!employeeResult.IsSuccess)
        {
            ConsoleWriter.Error(employeeResult.Error);
            ConsoleWriter.Pause();
            return;
        }

        var employee = employeeResult.Value!;

        while (true)
        {
            ConsoleWriter.ShowHeader($"Skills — {employee.FullName}");
            var listResult = await _skills.ListForEmployeeAsync(employee.Id);
            if (!listResult.IsSuccess)
            {
                ConsoleWriter.Error(listResult.Error);
                ConsoleWriter.Pause();
                return;
            }

            var items = listResult.Value!;
            PrintSkills(items);

            ConsoleWriter.WriteLine();
            ConsoleWriter.WriteLine("1. Add Skill");
            ConsoleWriter.WriteLine("2. Update Proficiency Level");
            ConsoleWriter.WriteLine("3. Remove Skill");
            ConsoleWriter.WriteLine("4. Back");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1: await AddAsync(employee.Id); break;
                case 2: await UpdateAsync(employee.Id, items); break;
                case 3: await RemoveAsync(employee.Id, items); break;
                case 4: return;
                default:
                    ConsoleWriter.Warn("Invalid option.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }

    private async Task AddAsync(int employeeId)
    {
        var skillName = ConsolePrompt.ReadRequired("Skill Name: ");
        var category = SkillCategoryPrompt.Ask();
        if (category is null) { ConsoleWriter.Warn("Cancelled."); ConsoleWriter.Pause(); return; }

        var proficiency = ProficiencyPrompt.Ask();
        if (proficiency is null) { ConsoleWriter.Warn("Cancelled."); ConsoleWriter.Pause(); return; }

        var result = await _skills.AddAsync(
            employeeId,
            new AddSkillRequest(skillName, category.Value, proficiency.Value));

        if (result.IsSuccess) ConsoleWriter.Success("Skill added.");
        else ConsoleWriter.Error(result.Error);
        ConsoleWriter.Pause();
    }

    private async Task UpdateAsync(int employeeId, IReadOnlyList<EmployeeSkillItem> items)
    {
        var target = PickSkillByPosition(items, "Enter skill # to update: ");
        if (target is null) return;

        var proficiency = ProficiencyPrompt.Ask();
        if (proficiency is null) { ConsoleWriter.Warn("Cancelled."); ConsoleWriter.Pause(); return; }

        var result = await _skills.UpdateProficiencyAsync(
            employeeId,
            target.SkillId,
            new UpdateProficiencyRequest(proficiency.Value));

        if (result.IsSuccess) ConsoleWriter.Success("Proficiency updated.");
        else ConsoleWriter.Error(result.Error);
        ConsoleWriter.Pause();
    }

    private async Task RemoveAsync(int employeeId, IReadOnlyList<EmployeeSkillItem> items)
    {
        var target = PickSkillByPosition(items, "Enter skill # to remove: ");
        if (target is null) return;

        var confirm = ConsolePrompt.ReadString($"Remove '{target.SkillName}'? [Y] Yes  [B] Cancel: ")
            .Trim().ToUpperInvariant();
        if (confirm != "Y") { ConsoleWriter.Warn("Cancelled."); ConsoleWriter.Pause(); return; }

        var result = await _skills.RemoveAsync(employeeId, target.SkillId);
        if (result.IsSuccess) ConsoleWriter.Success("Skill removed.");
        else ConsoleWriter.Error(result.Error);
        ConsoleWriter.Pause();
    }

    private static EmployeeSkillItem? PickSkillByPosition(IReadOnlyList<EmployeeSkillItem> items, string prompt)
    {
        if (items.Count == 0)
        {
            ConsoleWriter.Warn("This employee has no skills yet.");
            ConsoleWriter.Pause();
            return null;
        }

        var position = ConsolePrompt.ReadInt(prompt);
        if (position < 1 || position > items.Count)
        {
            ConsoleWriter.Warn($"Pick a number between 1 and {items.Count}.");
            ConsoleWriter.Pause();
            return null;
        }
        return items[position - 1];
    }

    private static void PrintSkills(IReadOnlyList<EmployeeSkillItem> items)
    {
        ConsoleWriter.WriteLine("Current Skills:");
        if (items.Count == 0)
        {
            ConsoleWriter.WriteLine("  (none)");
            return;
        }

        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];
            var line = $"  {index + 1,2}. {item.SkillName,-22}  {item.Category,-10}  {item.Proficiency}";
            ConsoleWriter.WriteLine(line);
        }
    }
}
