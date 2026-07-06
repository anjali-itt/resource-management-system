using System.Text;
using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Ai;
using PRM.Contracts.Common;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Ai;

public sealed class AiRiskSummaryService : IAiRiskSummaryService
{
    private readonly IProjectRepository _projects;
    private readonly ITimesheetRepository _timesheets;
    private readonly ILlmClientFactory _llmFactory;

    public AiRiskSummaryService(
        IProjectRepository projects,
        ITimesheetRepository timesheets,
        ILlmClientFactory llmFactory)
    {
        _projects = projects;
        _timesheets = timesheets;
        _llmFactory = llmFactory;
    }

    public async Task<Result<RiskSummaryDto>> GenerateAsync(
        int projectId,
        int requestingUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var project = await _projects.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
            return Result<RiskSummaryDto>.Failure($"Project {projectId} not found.");

        if (!isAdmin && project.ManagerUserId != requestingUserId)
            return Result<RiskSummaryDto>.Failure("You can only summarise projects you manage.");

        var stats = await _timesheets.GetProjectStatsAsync(projectId, cancellationToken);
        var prompt = BuildPrompt(project, stats);

        var llm = await _llmFactory.GetActiveAsync(cancellationToken);
        if (llm.IsAvailable)
        {
            var llmResult = await llm.CompleteAsync(prompt, cancellationToken);
            if (llmResult.IsSuccess)
                return Result<RiskSummaryDto>.Success(
                    new RiskSummaryDto(project.Id, project.Name, llmResult.Value!, IsFallback: false, DateTime.UtcNow));
        }

        var fallback = BuildFallback(project, stats);
        return Result<RiskSummaryDto>.Success(
            new RiskSummaryDto(project.Id, project.Name, fallback, IsFallback: true, DateTime.UtcNow));
    }

    private static string BuildPrompt(Project project, ProjectTimesheetStats stats)
    {
        var doneSp = project.Milestones.Where(m => m.Status == MilestoneStatus.DONE).Sum(m => m.StoryPoints);

        var builder = new StringBuilder();
        builder.AppendLine("You are a project management assistant. In 2–3 plain English sentences, summarise the current risk for this project and suggest the single most important next action. Do not use markdown.");
        builder.AppendLine();
        builder.AppendLine($"Project: {project.Name}");
        builder.AppendLine($"Dates: {project.StartDate:yyyy-MM-dd} to {project.EndDate:yyyy-MM-dd}");
        builder.AppendLine($"Status: {project.Status}");
        builder.AppendLine($"Current health: {project.Health}");
        builder.AppendLine($"Story points: {doneSp}/{project.TotalStoryPoints}");
        builder.AppendLine($"Total timesheet hours logged: {stats.TotalHoursLogged} across {stats.EntryCount} entries");
        builder.AppendLine($"Missed timesheets on this project's contributors: {stats.MissedTimesheetCount}");
        builder.AppendLine();
        builder.AppendLine("Milestones:");
        foreach (var milestone in project.Milestones.OrderBy(m => m.DueDate))
            builder.AppendLine($"- {milestone.Title} (due {milestone.DueDate:yyyy-MM-dd}) — {milestone.Status}, {milestone.StoryPoints} SP");

        return builder.ToString();
    }

    private static string BuildFallback(Project project, ProjectTimesheetStats stats)
    {
        var doneSp = project.Milestones.Where(m => m.Status == MilestoneStatus.DONE).Sum(m => m.StoryPoints);
        var overdue = project.Milestones
            .Where(m => m.Status != MilestoneStatus.DONE && m.DueDate.Date < DateTime.UtcNow.Date)
            .ToList();

        var lead = project.Health switch
        {
            ProjectHealth.ON_TRACK => $"{project.Name} is on track: {doneSp}/{project.TotalStoryPoints} story points complete.",
            ProjectHealth.ATTENTION => $"{project.Name} needs attention: progress is behind expected pace ({doneSp}/{project.TotalStoryPoints} SP).",
            ProjectHealth.AT_RISK => $"{project.Name} is at risk: only {doneSp}/{project.TotalStoryPoints} story points delivered.",
            _ => $"{project.Name}: {doneSp}/{project.TotalStoryPoints} story points complete.",
        };

        var overdueClause = overdue.Count == 0
            ? "No milestones are overdue."
            : $"{overdue.Count} milestone(s) are overdue, including \"{overdue[0].Title}\".";

        var timesheetClause = stats.MissedTimesheetCount == 0
            ? $"Contributors have logged {stats.TotalHoursLogged} hours so far."
            : $"{stats.MissedTimesheetCount} contributor timesheet(s) have been missed — chase up the team.";

        return $"{lead} {overdueClause} {timesheetClause}";
    }
}
