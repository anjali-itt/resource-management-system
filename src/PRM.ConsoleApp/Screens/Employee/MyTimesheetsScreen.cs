using PRM.Contracts.Timesheets;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Employee;

internal sealed class MyTimesheetsScreen
{
    private readonly ITimesheetService _timesheets;
    private readonly UserSession _session;

    public MyTimesheetsScreen(ITimesheetService timesheets, UserSession session)
    {
        _timesheets = timesheets;
        _session = session;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("My Timesheets");

        if (_session.UserId is null)
        {
            ConsoleWriter.Error("Not signed in.");
            ConsoleWriter.Pause();
            return;
        }

        var result = await _timesheets.ListMineAsync(_session.UserId.Value);
        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return;
        }

        var rows = result.Value!;
        if (rows.Count == 0)
        {
            ConsoleWriter.WriteLine("(you haven't submitted any timesheets yet)");
            ConsoleWriter.Pause();
            return;
        }

        foreach (var row in rows)
            Render(row);

        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"Total: {rows.Count} timesheet(s).");
        ConsoleWriter.Pause();
    }

    private static void Render(TimesheetSummary row)
    {
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine(
            $"Week {row.WeekStartDate:dd-MM-yyyy}   " +
            $"Status: {row.Status}   Hours: {row.TotalHours}   Submitted: {row.SubmittedAt:dd-MM-yyyy HH:mm}");

        foreach (var entry in row.Entries)
            ConsoleWriter.WriteLine($"   - {entry.ProjectName} [{entry.ActivityTagName}] : {entry.HoursWorked}h");
    }
}
