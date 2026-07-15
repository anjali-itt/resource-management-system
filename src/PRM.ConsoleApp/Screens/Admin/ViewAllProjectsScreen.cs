using PRM.Contracts.Projects;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ViewAllProjectsScreen
{
    private readonly IProjectManagementService _projects;

    public ViewAllProjectsScreen(IProjectManagementService projects) => _projects = projects;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("All Projects");

        var result = await _projects.ListAsync();
        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return;
        }

        var items = result.Value!;
        PrintTable(items);

        ConsoleWriter.WriteLine($"Total: {items.Count}");
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("[B] Back");
        _ = ConsolePrompt.ReadString("Press B then Enter to go back: ");
    }

    private static void PrintTable(IReadOnlyList<ProjectListItem> items)
    {
        ConsoleWriter.WriteLine(ProjectTableFormatter.Header());
        ConsoleWriter.WriteLine(ProjectTableFormatter.Separator());

        if (items.Count == 0)
        {
            ConsoleWriter.WriteLine("(no projects)");
        }
        else
        {
            foreach (var item in items)
                ConsoleWriter.WriteLine(ProjectTableFormatter.Row(item));
        }

        ConsoleWriter.WriteLine(ProjectTableFormatter.Separator());
    }
}
