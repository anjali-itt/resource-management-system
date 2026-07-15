namespace PRM.Server.Scheduler;

public sealed class SchedulerSettings
{
    public const string SectionName = "Scheduler";

    public int IntervalSeconds { get; set; } = 300;
    public int InitialDelaySeconds { get; set; } = 30;
}
