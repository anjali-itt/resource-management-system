using PRM.Contracts.Allocations;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Manager;

internal sealed class ResourceDashboardScreen
{
    private readonly IAllocationService _allocations;

    public ResourceDashboardScreen(IAllocationService allocations) => _allocations = allocations;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Resource Dashboard");

        var result = await _allocations.GetResourceDashboardAsync();
        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return;
        }

        var rows = result.Value!;
        PrintTable(rows);

        ConsoleWriter.WriteLine($"Total: {rows.Count}");
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("[B] Back");
        _ = ConsolePrompt.ReadString("Press B then Enter to go back: ");
    }

    private static void PrintTable(IReadOnlyList<ResourceDashboardRow> rows)
    {
        ConsoleWriter.WriteLine(ResourceDashboardFormatter.Header());
        ConsoleWriter.WriteLine(ResourceDashboardFormatter.Separator());

        if (rows.Count == 0)
        {
            ConsoleWriter.WriteLine("(no active employees)");
        }
        else
        {
            foreach (var row in rows)
                ConsoleWriter.WriteLine(ResourceDashboardFormatter.Row(row));
        }

        ConsoleWriter.WriteLine(ResourceDashboardFormatter.Separator());
    }
}
