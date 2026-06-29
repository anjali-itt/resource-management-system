using PRM.Contracts.Allocations;
using PRM.Contracts.Timesheets;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Employee;

internal sealed class SubmitTimesheetScreen
{
    private readonly ITimesheetService _timesheets;
    private readonly IAllocationService _allocations;
    private readonly UserSession _session;

    public SubmitTimesheetScreen(
        ITimesheetService timesheets,
        IAllocationService allocations,
        UserSession session)
    {
        _timesheets = timesheets;
        _allocations = allocations;
        _session = session;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Submit Timesheet");

        if (_session.UserId is null)
        {
            ConsoleWriter.Error("Not signed in.");
            ConsoleWriter.Pause();
            return;
        }

        var weekStart = DatePrompt.Ask("Week Start (Mon)    ");
        if (weekStart is null) { Cancel(); return; }
        var weekEnd = weekStart.Value.AddDays(6);

        var allocationsResult = await _allocations.ListMyAllocationsAsync(_session.UserId.Value);
        if (!allocationsResult.IsSuccess)
        {
            ConsoleWriter.Error(allocationsResult.Error);
            ConsoleWriter.Pause();
            return;
        }

        var projects = SelectProjectsForWeek(allocationsResult.Value!, weekStart.Value, weekEnd);
        if (projects.Count == 0)
        {
            ConsoleWriter.Warn($"No active allocations for the week starting {DatePrompt.Format(weekStart.Value)}.");
            ConsoleWriter.Pause();
            return;
        }

        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"Logging hours for week {DatePrompt.Format(weekStart.Value)} – {DatePrompt.Format(weekEnd)}");
        ConsoleWriter.WriteLine("Cap per project = utilisation% * 40 / 100. Weekly cap = 40 hours.");
        ConsoleWriter.WriteLine();

        var entries = new List<TimesheetEntryInput>();
        foreach (var project in projects)
        {
            var cap = project.UtilisationPercent * 40 / 100;
            var hours = ConsolePrompt.ReadInt($"{project.ProjectName} (cap {cap}h) hours worked: ");
            entries.Add(new TimesheetEntryInput(project.ProjectId, hours));
        }

        var request = new SubmitTimesheetRequest(weekStart.Value, entries);
        var result = await _timesheets.SubmitAsync(_session.UserId.Value, request);
        if (result.IsSuccess)
            ConsoleWriter.Success($"Timesheet submitted (ID {result.Value}).");
        else
            ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }

    private static IReadOnlyList<MyAllocationItem> SelectProjectsForWeek(
        IReadOnlyList<MyAllocationItem> allocations,
        DateTime weekStart,
        DateTime weekEnd)
    {
        return allocations
            .Where(a => a.IsActive && a.FromDate.Date <= weekEnd.Date && a.ToDate.Date >= weekStart.Date)
            .GroupBy(a => a.ProjectId)
            .Select(g =>
            {
                var first = g.First();
                var totalUtil = g.Sum(a => a.UtilisationPercent);
                return first with { UtilisationPercent = totalUtil };
            })
            .ToList();
    }

    private static void Cancel()
    {
        ConsoleWriter.Warn("Cancelled.");
        ConsoleWriter.Pause();
    }
}
