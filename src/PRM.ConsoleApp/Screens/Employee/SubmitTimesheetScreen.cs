using PRM.Contracts.ActivityTags;
using PRM.Contracts.Allocations;
using PRM.Contracts.Timesheets;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Employee;

internal sealed class SubmitTimesheetScreen
{
    private readonly ITimesheetService _timesheets;
    private readonly IAllocationService _allocations;
    private readonly IActivityTagService _activityTags;
    private readonly UserSession _session;

    public SubmitTimesheetScreen(
        ITimesheetService timesheets,
        IAllocationService allocations,
        IActivityTagService activityTags,
        UserSession session)
    {
        _timesheets = timesheets;
        _allocations = allocations;
        _activityTags = activityTags;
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

        var tagsResult = await _activityTags.ListAsync();
        if (!tagsResult.IsSuccess || tagsResult.Value!.Count == 0)
        {
            ConsoleWriter.Error(tagsResult.IsSuccess ? "No activity tags are configured." : tagsResult.Error);
            ConsoleWriter.Pause();
            return;
        }
        var tags = tagsResult.Value!;

        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"Logging hours for week {DatePrompt.Format(weekStart.Value)} – {DatePrompt.Format(weekEnd)}");
        ConsoleWriter.WriteLine("Cap per project = utilisation% * 40 / 100. Weekly cap = 40 hours.");
        ConsoleWriter.WriteLine();
        RenderTagOptions(tags);
        ConsoleWriter.WriteLine();

        var entries = new List<TimesheetEntryInput>();
        foreach (var project in projects)
        {
            var cap = project.UtilisationPercent * 40 / 100;
            var tagId = ReadTagChoice(tags, $"{project.ProjectName}: activity tag # ");
            var hours = ConsolePrompt.ReadInt($"{project.ProjectName} (cap {cap}h) hours worked: ");
            entries.Add(new TimesheetEntryInput(project.ProjectId, tagId, hours));
        }

        var request = new SubmitTimesheetRequest(weekStart.Value, entries);
        var result = await _timesheets.SubmitAsync(_session.UserId.Value, request);
        if (result.IsSuccess)
            ConsoleWriter.Success($"Timesheet submitted (ID {result.Value}).");
        else
            ConsoleWriter.Error(result.Error);

        ConsoleWriter.Pause();
    }

    private static void RenderTagOptions(IReadOnlyList<ActivityTagItem> tags)
    {
        ConsoleWriter.WriteLine("Activity tags:");
        for (var i = 0; i < tags.Count; i++)
            ConsoleWriter.WriteLine($"  {i + 1}. {tags[i].Name}");
    }

    private static int ReadTagChoice(IReadOnlyList<ActivityTagItem> tags, string prompt)
    {
        while (true)
        {
            var choice = ConsolePrompt.ReadInt(prompt);
            if (choice >= 1 && choice <= tags.Count)
                return tags[choice - 1].Id;
            ConsoleWriter.Warn($"Pick a number between 1 and {tags.Count}.");
        }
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
