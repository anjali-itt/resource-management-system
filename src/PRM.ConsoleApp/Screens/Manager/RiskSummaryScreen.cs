using PRM.Contracts.Ai;
using PRM.ConsoleApp.Session;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Manager;

internal sealed class RiskSummaryScreen
{
    private readonly IAiRiskSummaryService _riskSummary;
    private readonly UserSession _session;

    public RiskSummaryScreen(IAiRiskSummaryService riskSummary, UserSession session)
    {
        _riskSummary = riskSummary;
        _session = session;
    }

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("AI — Project Risk Summary");

        if (_session.UserId is null)
        {
            ConsoleWriter.Error("Not signed in.");
            ConsoleWriter.Pause();
            return;
        }

        var projectId = ConsolePrompt.ReadInt("Enter Project ID: ");
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("Contacting AI...");

        var result = await _riskSummary.GenerateAsync(projectId, _session.UserId.Value, isAdmin: false);
        ConsoleWriter.WriteLine();

        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return;
        }

        var summary = result.Value!;
        ConsoleWriter.WriteLine($"Project: {summary.ProjectName} (ID {summary.ProjectId})");
        ConsoleWriter.WriteLine($"Generated: {summary.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC" + (summary.IsFallback ? "  [FALLBACK — LLM unavailable]" : "  [LLM]"));
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine(summary.Summary);
        ConsoleWriter.Pause();
    }
}
