using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public sealed class Timesheet
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime WeekStartDate { get; set; }
    public TimesheetStatus Status { get; set; } = TimesheetStatus.SUBMITTED;
    public int TotalHours { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Employee? Employee { get; set; }
    public ICollection<TimesheetEntry> Entries { get; set; } = new List<TimesheetEntry>();
}
