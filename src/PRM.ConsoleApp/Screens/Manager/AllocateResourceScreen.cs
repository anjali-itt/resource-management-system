using PRM.Contracts.Allocations;
using PRM.Contracts.Projects;
using PRM.ConsoleApp.Screens.Admin;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Manager;

internal sealed class AllocateResourceScreen
{
    private readonly IAllocationService _allocations;
    private readonly IProjectManagementService _projects;
    private readonly UserSession _session;

    public AllocateResourceScreen(
        IAllocationService allocations,
        IProjectManagementService projects,
        UserSession session)
    {
        _allocations = allocations;
        _projects = projects;
        _session = session;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Allocate Resource");

        if (_session.UserId is null)
        {
            ConsoleWriter.Error("Not signed in.");
            ConsoleWriter.Pause();
            return;
        }

        if (!await PrintMyProjectsAsync()) return;
        if (!await PrintResourceDashboardAsync()) return;

        var projectId = ConsolePrompt.ReadInt("Project ID          : ");
        var employeeId = ConsolePrompt.ReadInt("Employee ID         : ");
        var utilisation = ConsolePrompt.ReadInt("Utilisation %       : ");

        var fromDate = DatePrompt.Ask("From Date           ");
        if (fromDate is null) { Cancel(); return; }

        var toDate = DatePrompt.Ask("To Date             ");
        if (toDate is null) { Cancel(); return; }

        var request = new CreateAllocationRequest(employeeId, projectId, utilisation, fromDate.Value, toDate.Value);
        var result = await _allocations.CreateAsync(_session.UserId.Value, request);
        if (result.IsSuccess)
            ConsoleWriter.Success($"Allocation created (ID {result.Value}).");
        else
            ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }

    private async Task<bool> PrintMyProjectsAsync()
    {
        var result = await _projects.ListForManagerAsync(_session.UserId!.Value);
        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return false;
        }

        ConsoleWriter.WriteLine("Your projects:");
        ConsoleWriter.WriteLine(ProjectTableFormatter.Header());
        ConsoleWriter.WriteLine(ProjectTableFormatter.Separator());
        if (result.Value!.Count == 0)
            ConsoleWriter.WriteLine("(no projects assigned to you)");
        else
            foreach (var item in result.Value!)
                ConsoleWriter.WriteLine(ProjectTableFormatter.Row(item));
        ConsoleWriter.WriteLine(ProjectTableFormatter.Separator());
        ConsoleWriter.WriteLine();
        return true;
    }

    private async Task<bool> PrintResourceDashboardAsync()
    {
        var result = await _allocations.GetResourceDashboardAsync();
        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return false;
        }

        ConsoleWriter.WriteLine("Employees:");
        ConsoleWriter.WriteLine(ResourceDashboardFormatter.Header());
        ConsoleWriter.WriteLine(ResourceDashboardFormatter.Separator());
        if (result.Value!.Count == 0)
            ConsoleWriter.WriteLine("(no active employees)");
        else
            foreach (var row in result.Value!)
                ConsoleWriter.WriteLine(ResourceDashboardFormatter.Row(row));
        ConsoleWriter.WriteLine(ResourceDashboardFormatter.Separator());
        ConsoleWriter.WriteLine();
        return true;
    }

    private static void Cancel()
    {
        ConsoleWriter.Warn("Cancelled.");
        ConsoleWriter.Pause();
    }
}
