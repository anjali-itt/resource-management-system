using PRM.Contracts.Allocations;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class ViewAllAllocationsScreen
{
    private readonly IAllocationService _allocations;

    public ViewAllAllocationsScreen(IAllocationService allocations) => _allocations = allocations;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("All Allocations");

        var result = await _allocations.ListAllAsync();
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

    private static void PrintTable(IReadOnlyList<AllocationListItem> items)
    {
        ConsoleWriter.WriteLine(AllocationTableFormatter.Header());
        ConsoleWriter.WriteLine(AllocationTableFormatter.Separator());

        if (items.Count == 0)
        {
            ConsoleWriter.WriteLine("(no allocations)");
        }
        else
        {
            foreach (var item in items)
                ConsoleWriter.WriteLine(AllocationTableFormatter.Row(item));
        }

        ConsoleWriter.WriteLine(AllocationTableFormatter.Separator());
    }
}
