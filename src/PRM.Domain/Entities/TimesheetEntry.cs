namespace PRM.Domain.Entities;

public sealed class TimesheetEntry
{
    public int Id { get; set; }
    public int TimesheetId { get; set; }
    public int ProjectId { get; set; }
    public int HoursWorked { get; set; }

    public Timesheet? Timesheet { get; set; }
    public Project? Project { get; set; }
}
