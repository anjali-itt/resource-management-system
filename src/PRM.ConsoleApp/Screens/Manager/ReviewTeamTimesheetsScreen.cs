using PRM.Contracts.Timesheets;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Manager;

internal sealed class ReviewTeamTimesheetsScreen
{
    private readonly ITimesheetService _timesheets;
    private readonly UserSession _session;

    public ReviewTeamTimesheetsScreen(ITimesheetService timesheets, UserSession session)
    {
        _timesheets = timesheets;
        _session = session;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("Team Timesheets");

        if (_session.UserId is null)
        {
            ConsoleWriter.Error("Not signed in.");
            ConsoleWriter.Pause();
            return;
        }

        var result = await _timesheets.ListForManagerAsync(_session.UserId.Value);
        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return;
        }

        var rows = result.Value!;
        if (rows.Count == 0)
        {
            ConsoleWriter.WriteLine("(no timesheets submitted by your team yet)");
            ConsoleWriter.Pause();
            return;
        }

        foreach (var row in rows)
            Render(row);

        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine($"Total: {rows.Count} timesheet(s).");
        ConsoleWriter.Pause();
    }

    private static void Render(TeamTimesheetSummary row)
    {
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine(
            $"Week {row.WeekStartDate:dd-MM-yyyy}   {row.EmployeeName} (Emp #{row.EmployeeId})   " +
            $"Status: {row.Status}   Hours: {row.TotalHours}   Submitted: {row.SubmittedAt:dd-MM-yyyy HH:mm}");

        foreach (var entry in row.Entries)
            ConsoleWriter.WriteLine($"   - {entry.ProjectName} [{entry.ActivityTagName}] : {entry.HoursWorked}h");
    }
}
