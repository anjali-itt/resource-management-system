namespace PRM.Contracts.Timesheets;

public sealed record TimesheetEntryItem(int ProjectId, string ProjectName, int HoursWorked);
