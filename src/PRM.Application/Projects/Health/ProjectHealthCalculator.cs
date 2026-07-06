using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Projects.Health;

public sealed record ProjectHealthThresholds(int AmberRatioPercent, int RedRatioPercent);

public static class ProjectHealthCalculator
{
    public static ProjectHealth Calculate(Project project, ProjectHealthThresholds thresholds, DateTime nowUtc)
    {
        if (project.Status is ProjectStatus.PLANNED or ProjectStatus.ON_HOLD or ProjectStatus.COMPLETED)
            return ProjectHealth.ON_TRACK;

        var today = nowUtc.Date;
        if (project.StartDate.Date > today)
            return ProjectHealth.ON_TRACK;

        if (project.TotalStoryPoints <= 0)
            return ProjectHealth.ON_TRACK;

        var expectedPercent = ExpectedProgressPercent(project, today);
        if (expectedPercent <= 0)
            return ProjectHealth.ON_TRACK;

        var actualPercent = ActualProgressPercent(project);
        var ratioPercent = actualPercent * 100 / expectedPercent;

        if (ratioPercent >= thresholds.AmberRatioPercent) return ProjectHealth.ON_TRACK;
        if (ratioPercent >= thresholds.RedRatioPercent) return ProjectHealth.ATTENTION;
        return ProjectHealth.AT_RISK;
    }

    private static int ExpectedProgressPercent(Project project, DateTime today)
    {
        var totalDays = (project.EndDate.Date - project.StartDate.Date).TotalDays;
        if (totalDays <= 0) return 100;

        var elapsedDays = (today - project.StartDate.Date).TotalDays;
        var percent = (int)(elapsedDays * 100 / totalDays);
        return Math.Clamp(percent, 0, 100);
    }

    private static int ActualProgressPercent(Project project)
    {
        var done = project.Milestones
            .Where(m => m.Status == MilestoneStatus.DONE)
            .Sum(m => m.StoryPoints);
        return done * 100 / project.TotalStoryPoints;
    }
}
