using PRM.Contracts.Projects;
using PRM.Contracts.Projects.Milestones;
using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ManageMilestonesScreen
{
    private readonly IProjectManagementService _projects;
    private readonly IMilestoneService _milestones;

    public ManageMilestonesScreen(
        IProjectManagementService projects,
        IMilestoneService milestones)
    {
        _projects = projects;
        _milestones = milestones;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Milestones");
        var projectId = ConsolePrompt.ReadInt("Enter Project ID: ");

        var projectResult = await _projects.GetByIdAsync(projectId);
        if (!projectResult.IsSuccess)
        {
            ConsoleWriter.Error(projectResult.Error);
            ConsoleWriter.Pause();
            return;
        }

        var project = projectResult.Value!;

        while (true)
        {
            ConsoleWriter.ShowHeader($"Milestones — {project.Name}");
            var listResult = await _milestones.ListForProjectAsync(project.Id);
            if (!listResult.IsSuccess)
            {
                ConsoleWriter.Error(listResult.Error);
                ConsoleWriter.Pause();
                return;
            }

            var milestones = listResult.Value!;
            PrintMilestones(milestones);
            PrintTotals(milestones, project.TotalStoryPoints);

            ConsoleWriter.WriteLine();
            ConsoleWriter.WriteLine("1. Add Milestone");
            ConsoleWriter.WriteLine("2. Update Milestone Status");
            ConsoleWriter.WriteLine("3. Back");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1: await AddAsync(project.Id); break;
                case 2: await UpdateStatusAsync(project.Id, milestones); break;
                case 3: return;
                default:
                    ConsoleWriter.Warn("Invalid option.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }

    private async Task AddAsync(int projectId)
    {
        var title = ConsolePrompt.ReadRequired("Milestone Title : ");
        var dueDate = DatePrompt.Ask("Due Date        ");
        if (dueDate is null) { Cancel(); return; }

        var storyPoints = ConsolePrompt.ReadInt("Story Points    : ");

        var result = await _milestones.AddAsync(projectId, new AddMilestoneRequest(title, dueDate.Value, storyPoints));
        if (result.IsSuccess) ConsoleWriter.Success("Milestone added.");
        else ConsoleWriter.Error(result.Error);
        ConsoleWriter.Pause();
    }

    private async Task UpdateStatusAsync(int projectId, IReadOnlyList<MilestoneItem> milestones)
    {
        if (milestones.Count == 0)
        {
            ConsoleWriter.Warn("This project has no milestones yet.");
            ConsoleWriter.Pause();
            return;
        }

        var position = ConsolePrompt.ReadInt("Enter milestone # : ");
        if (position < 1 || position > milestones.Count)
        {
            ConsoleWriter.Warn($"Pick a number between 1 and {milestones.Count}.");
            ConsoleWriter.Pause();
            return;
        }

        var target = milestones[position - 1];
        var status = MilestoneStatusPrompt.Ask();
        if (status is null) { Cancel(); return; }

        var result = await _milestones.UpdateStatusAsync(projectId, target.Id, new UpdateMilestoneStatusRequest(status.Value));
        if (result.IsSuccess) ConsoleWriter.Success("Milestone updated.");
        else ConsoleWriter.Error(result.Error);
        ConsoleWriter.Pause();
    }

    private static void PrintMilestones(IReadOnlyList<MilestoneItem> milestones)
    {
        ConsoleWriter.WriteLine($"{"#",-4}{"Title",-22}{"Due Date",-14}{"Story Pts",-12}Status");
        ConsoleWriter.WriteLine(new string('-', 72));
        if (milestones.Count == 0)
        {
            ConsoleWriter.WriteLine("(no milestones)");
            return;
        }
        for (var i = 0; i < milestones.Count; i++)
        {
            var m = milestones[i];
            ConsoleWriter.WriteLine(
                $"{i + 1,-4}{Truncate(m.Title, 22),-22}{DatePrompt.Format(m.DueDate),-14}{m.StoryPoints,-12}{m.Status}");
        }
    }

    private static void PrintTotals(IReadOnlyList<MilestoneItem> milestones, int projectTotalStoryPoints)
    {
        var milestoneTotal = milestones.Sum(m => m.StoryPoints);
        var completed = milestones.Where(m => m.Status == MilestoneStatus.DONE).Sum(m => m.StoryPoints);
        var remaining = milestoneTotal - completed;
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"Project Total: {projectTotalStoryPoints} SP   |   Milestone Sum: {milestoneTotal} SP   |   Completed: {completed} SP   |   Remaining: {remaining} SP");
    }

    private static void Cancel()
    {
        ConsoleWriter.Warn("Cancelled.");
        ConsoleWriter.Pause();
    }

    private static string Truncate(string value, int width) =>
        value.Length <= width ? value : value[..width];
}
