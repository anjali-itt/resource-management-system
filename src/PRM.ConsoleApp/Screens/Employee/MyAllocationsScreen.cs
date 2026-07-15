using PRM.Contracts.Allocations;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Employee;

internal sealed class MyAllocationsScreen
{
    private readonly IAllocationService _allocations;
    private readonly UserSession _session;

    public MyAllocationsScreen(IAllocationService allocations, UserSession session)
    {
        _allocations = allocations;
        _session = session;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("My Allocations");

        if (_session.UserId is null)
        {
            ConsoleWriter.Error("Not signed in.");
            ConsoleWriter.Pause();
            return;
        }

        var result = await _allocations.ListMyAllocationsAsync(_session.UserId.Value);
        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return;
        }

        PrintTable(result.Value!);

        ConsoleWriter.WriteLine($"Total: {result.Value!.Count}");
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("[B] Back");
        _ = ConsolePrompt.ReadString("Press B then Enter to go back: ");
    }

    private static void PrintTable(IReadOnlyList<MyAllocationItem> items)
    {
        ConsoleWriter.WriteLine(MyAllocationTableFormatter.Header());
        ConsoleWriter.WriteLine(MyAllocationTableFormatter.Separator());

        if (items.Count == 0)
            ConsoleWriter.WriteLine("(no current allocations)");
        else
            foreach (var item in items)
                ConsoleWriter.WriteLine(MyAllocationTableFormatter.Row(item));

        ConsoleWriter.WriteLine(MyAllocationTableFormatter.Separator());
    }
}
