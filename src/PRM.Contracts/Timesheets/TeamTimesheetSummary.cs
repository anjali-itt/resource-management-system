using PRM.Domain.Enums;

namespace PRM.Contracts.Timesheets;

public sealed record TeamTimesheetSummary(
    int TimesheetId,
    int EmployeeId,
    string EmployeeName,
    DateTime WeekStartDate,
    TimesheetStatus Status,
    int TotalHours,
    DateTime SubmittedAt,
    IReadOnlyList<TimesheetEntryItem> Entries);
