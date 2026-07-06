using System.Text;
using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Ai;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Email;

public sealed class AtRiskEmailNotifier : IAtRiskEmailNotifier
{
    private const int SuggestedHelpCount = 3;

    private readonly IUserRepository _users;
    private readonly IAiRiskSummaryService _riskSummary;
    private readonly IAiSkillMatcherService _skillMatcher;
    private readonly IEmailSender _email;

    public AtRiskEmailNotifier(
        IUserRepository users,
        IAiRiskSummaryService riskSummary,
        IAiSkillMatcherService skillMatcher,
        IEmailSender email)
    {
        _users = users;
        _riskSummary = riskSummary;
        _skillMatcher = skillMatcher;
        _email = email;
    }

    public async Task NotifyAsync(Project project, CancellationToken cancellationToken = default)
    {
        var manager = await _users.GetByIdAsync(project.ManagerUserId, cancellationToken);
        var managerEmail = manager?.Email;
        if (string.IsNullOrWhiteSpace(managerEmail)) return;

        var summaryTask = _riskSummary.GenerateAsync(project.Id, project.ManagerUserId, isAdmin: true, cancellationToken);
        var suggestTask = _skillMatcher.MatchAsync(
            new SkillMatchRequest($"Help for project {project.Name}: {project.Description}", SuggestedHelpCount),
            cancellationToken);

        await Task.WhenAll(summaryTask, suggestTask);
        var summaryResult = await summaryTask;
        var suggestResult = await suggestTask;

        var body = BuildBody(project, manager!, summaryResult.Value?.Summary, suggestResult.Value);
        var subject = $"PRM: {project.Name} is AT RISK";

        await _email.SendAsync(new EmailMessage(managerEmail, subject, body), cancellationToken);
    }

    private static string BuildBody(Project project, User manager, string? riskSummary, SkillMatchResponse? suggestions)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Hi {manager.FullName},");
        builder.AppendLine();
        builder.AppendLine($"Project '{project.Name}' has just been flagged AT RISK by the project health scheduler.");
        builder.AppendLine();
        builder.AppendLine("Project details:");
        builder.AppendLine($"  Name          : {project.Name}");
        builder.AppendLine($"  Manager       : {manager.FullName}");
        builder.AppendLine($"  Dates         : {project.StartDate:yyyy-MM-dd} to {project.EndDate:yyyy-MM-dd}");
        builder.AppendLine($"  Status        : {project.Status}");
        builder.AppendLine($"  Current health: AT_RISK (Red)");
        builder.AppendLine();

        builder.AppendLine("Milestones:");
        foreach (var milestone in project.Milestones.OrderBy(m => m.DueDate))
            builder.AppendLine($"  - {milestone.Title} (due {milestone.DueDate:yyyy-MM-dd}) — {milestone.Status}, {milestone.StoryPoints} SP");
        builder.AppendLine();

        builder.AppendLine("AI risk summary:");
        builder.AppendLine(string.IsNullOrWhiteSpace(riskSummary)
            ? "(unavailable)"
            : riskSummary);
        builder.AppendLine();

        if (suggestions is not null && suggestions.Candidates.Count > 0)
        {
            builder.AppendLine("Suggested help (employees whose skills could reduce the risk):");
            foreach (var candidate in suggestions.Candidates)
            {
                var skills = candidate.MatchedSkills.Count > 0
                    ? string.Join(", ", candidate.MatchedSkills)
                    : "(no direct skill match)";
                builder.AppendLine($"  - {candidate.EmployeeName} (Emp #{candidate.EmployeeId}) — {candidate.UtilisationPercent}% utilised; skills: {skills}");
            }
            builder.AppendLine();
        }

        builder.AppendLine("Act quickly — you can review the full project details in the PRM console.");
        builder.AppendLine();
        builder.AppendLine("— PRM System");
        return builder.ToString();
    }
}
