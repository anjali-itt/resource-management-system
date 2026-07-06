namespace PRM.Contracts.Timesheets;

public sealed record TimesheetEntryInput(int ProjectId, int ActivityTagId, int HoursWorked);
