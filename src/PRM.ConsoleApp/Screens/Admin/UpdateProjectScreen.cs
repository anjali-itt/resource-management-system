using PRM.Contracts.Projects;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class UpdateProjectScreen
{
    private readonly IProjectManagementService _projects;

    public UpdateProjectScreen(IProjectManagementService projects) => _projects = projects;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Update Project Details");

        var projectId = ConsolePrompt.ReadInt("Enter Project ID: ");
        var lookup = await _projects.GetByIdAsync(projectId);
        if (!lookup.IsSuccess)
        {
            ConsoleWriter.Error(lookup.Error);
            ConsoleWriter.Pause();
            return;
        }

        var current = lookup.Value!;
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"-- {current.Name} (Manager: {current.ManagerName}) --");
        ConsoleWriter.WriteLine("Press Enter to keep the current value.");
        ConsoleWriter.WriteLine();

        var name = ConsolePrompt.ReadStringWithDefault("Project Name        ", current.Name);
        var description = ConsolePrompt.ReadStringWithDefault("Description         ", current.Description);
        var startDate = DatePrompt.AskWithDefault("Start Date          ", current.StartDate);
        var endDate = DatePrompt.AskWithDefault("End Date            ", current.EndDate);

        ConsoleWriter.WriteLine($"Current status: {current.Status}");
        var status = ProjectStatusPrompt.Ask(includeCompleted: true) ?? current.Status;

        var managerInput = ConsolePrompt.ReadStringWithDefault("Manager User ID     ", current.ManagerUserId.ToString());
        if (!int.TryParse(managerInput, out var managerUserId))
        {
            ConsoleWriter.Error("Manager User ID must be a number.");
            ConsoleWriter.Pause();
            return;
        }

        var spInput = ConsolePrompt.ReadStringWithDefault("Total Story Points  ", current.TotalStoryPoints.ToString());
        if (!int.TryParse(spInput, out var totalStoryPoints))
        {
            ConsoleWriter.Error("Total Story Points must be a number.");
            ConsoleWriter.Pause();
            return;
        }

        var request = new UpdateProjectRequest(
            name, description, startDate, endDate, status, managerUserId, totalStoryPoints);

        var result = await _projects.UpdateAsync(current.Id, request);
        if (result.IsSuccess) ConsoleWriter.Success("Project updated.");
        else ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }
}
