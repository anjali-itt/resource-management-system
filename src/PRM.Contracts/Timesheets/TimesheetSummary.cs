using PRM.Domain.Enums;

namespace PRM.Contracts.Timesheets;

public sealed record TimesheetSummary(
    int Id,
    DateTime WeekStartDate,
    TimesheetStatus Status,
    int TotalHours,
    DateTime SubmittedAt,
    IReadOnlyList<TimesheetEntryItem> Entries);
