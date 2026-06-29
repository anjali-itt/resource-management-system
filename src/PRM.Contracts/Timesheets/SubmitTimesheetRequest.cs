namespace PRM.Contracts.Timesheets;

public sealed record SubmitTimesheetRequest(DateTime WeekStartDate, IReadOnlyList<TimesheetEntryInput> Entries);
