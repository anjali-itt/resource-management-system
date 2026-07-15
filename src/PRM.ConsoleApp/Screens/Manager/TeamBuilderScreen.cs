using PRM.Contracts.Ai;
using PRM.ConsoleApp.Screens.Admin;
using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Screens.Manager;

internal sealed class TeamBuilderScreen
{
    private readonly IAiTeamBuilderService _teamBuilder;

    public TeamBuilderScreen(IAiTeamBuilderService teamBuilder) => _teamBuilder = teamBuilder;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("AI — Team Builder");
        ConsoleWriter.WriteLine("Define every role needed for the project, then run a single search.");
        ConsoleWriter.WriteLine();

        var roles = new List<TeamBuilderRoleInput>();
        while (true)
        {
            var role = PromptForRole(roles.Count + 1);
            if (role is null) break;
            roles.Add(role);

            var another = ConsolePrompt.ReadString("Add another role? (y/N): ");
            if (!string.Equals(another, "y", StringComparison.OrdinalIgnoreCase)) break;
        }

        if (roles.Count == 0)
        {
            ConsoleWriter.Warn("No roles defined.");
            ConsoleWriter.Pause();
            return;
        }

        var availableFromRaw = ConsolePrompt.ReadStringWithDefault("Available from (yyyy-MM-dd, blank=today): ", string.Empty);
        DateTime? availableFrom = DateTime.TryParse(availableFromRaw, out var parsed) ? parsed.Date : null;

        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("Searching...");

        var result = await _teamBuilder.BuildAsync(new TeamBuilderRequest(roles, availableFrom));
        ConsoleWriter.WriteLine();

        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return;
        }

        Render(result.Value!);
        ConsoleWriter.Pause();
    }

    private static TeamBuilderRoleInput? PromptForRole(int index)
    {
        ConsoleWriter.WriteLine($"--- Role #{index} ---");
        var title = ConsolePrompt.ReadRequired("Role title (e.g. Senior Java Developer): ");
        var quantity = ConsolePrompt.ReadInt("How many people for this role: ");

        var skills = new List<RequiredSkillInput>();
        while (true)
        {
            var skillName = ConsolePrompt.ReadString("Required skill name (blank to finish): ");
            if (string.IsNullOrWhiteSpace(skillName)) break;
            var proficiency = ProficiencyPrompt.Ask();
            if (proficiency is null) return null;
            skills.Add(new RequiredSkillInput(skillName, proficiency.Value));
        }

        if (skills.Count == 0)
        {
            ConsoleWriter.Warn("Role must have at least one required skill.");
            return null;
        }

        return new TeamBuilderRoleInput(title, skills, Math.Max(1, quantity));
    }

    private static void Render(TeamBuilderResponse response)
    {
        ConsoleWriter.WriteLine($"Availability window: from {response.AvailableFromDate:yyyy-MM-dd}");
        ConsoleWriter.WriteLine($"Filled: {response.Filled.Count}   Unfilled: {response.Unfilled.Count}");
        ConsoleWriter.WriteLine();

        if (response.Filled.Count > 0)
        {
            ConsoleWriter.WriteLine("Filled roles:");
            foreach (var role in response.Filled)
            {
                ConsoleWriter.Success($"  {role.RoleTitle} -> {role.EmployeeName} (Emp #{role.EmployeeId}, {role.Department})");
                ConsoleWriter.WriteLine($"       Matched skills: {string.Join(", ", role.MatchedSkills)}");
                ConsoleWriter.WriteLine($"       Reason        : {role.Reason}");
            }
            ConsoleWriter.WriteLine();
        }

        if (response.Unfilled.Count > 0)
        {
            ConsoleWriter.WriteLine("Gaps:");
            foreach (var gap in response.Unfilled)
            {
                ConsoleWriter.Warn($"  {gap.RoleTitle} — {gap.Reason}");
                ConsoleWriter.WriteLine($"       {gap.Explanation}");
                if (gap.SoonestAvailableFromDate is not null)
                    ConsoleWriter.WriteLine($"       Soonest available: {gap.SoonestAvailableEmployeeName} on {gap.SoonestAvailableFromDate:yyyy-MM-dd}");
            }
        }
    }
}
