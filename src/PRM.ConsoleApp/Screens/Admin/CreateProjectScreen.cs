using PRM.Contracts.Projects;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class CreateProjectScreen
{
    private readonly IProjectManagementService _projects;

    public CreateProjectScreen(IProjectManagementService projects) => _projects = projects;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Create Project");

        var name = ConsolePrompt.ReadRequired("Project Name        : ");
        var description = ConsolePrompt.ReadString("Description         : ");

        var startDate = DatePrompt.Ask("Start Date          ");
        if (startDate is null) { Cancel(); return; }

        var endDate = DatePrompt.Ask("End Date            ");
        if (endDate is null) { Cancel(); return; }

        var status = ProjectStatusPrompt.Ask(includeCompleted: false);
        if (status is null) { Cancel(); return; }

        var managerUserId = ConsolePrompt.ReadInt("Manager User ID     : ");
        var totalStoryPoints = ConsolePrompt.ReadInt("Total Story Points  : ");

        var request = new CreateProjectRequest(
            name, description, startDate.Value, endDate.Value, status.Value, managerUserId, totalStoryPoints);

        var result = await _projects.CreateAsync(request);
        if (result.IsSuccess)
            ConsoleWriter.Success($"Project created (ID {result.Value}).");
        else
            ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }

    private static void Cancel()
    {
        ConsoleWriter.Warn("Cancelled.");
        ConsoleWriter.Pause();
    }
}
