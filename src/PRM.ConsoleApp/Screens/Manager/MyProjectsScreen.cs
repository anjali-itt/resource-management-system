using PRM.Contracts.Projects;
using PRM.ConsoleApp.Screens.Admin;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Manager;

internal sealed class MyProjectsScreen
{
    private readonly IProjectManagementService _projects;
    private readonly UserSession _session;

    public MyProjectsScreen(IProjectManagementService projects, UserSession session)
    {
        _projects = projects;
        _session = session;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("My Projects");

        if (_session.UserId is null)
        {
            ConsoleWriter.Error("Not signed in.");
            ConsoleWriter.Pause();
            return;
        }

        var result = await _projects.ListForManagerAsync(_session.UserId.Value);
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
            ConsoleWriter.WriteLine("(no projects assigned to you)");
        }
        else
        {
            foreach (var item in items)
                ConsoleWriter.WriteLine(ProjectTableFormatter.Row(item));
        }

        ConsoleWriter.WriteLine(ProjectTableFormatter.Separator());
    }
}
