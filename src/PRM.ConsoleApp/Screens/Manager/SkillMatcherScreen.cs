using PRM.Contracts.Ai;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Manager;

internal sealed class SkillMatcherScreen
{
    private const int DefaultMaxResults = 5;

    private readonly IAiSkillMatcherService _skillMatcher;

    public SkillMatcherScreen(IAiSkillMatcherService skillMatcher) => _skillMatcher = skillMatcher;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("AI — Skill Matcher");

        var query = ConsolePrompt.ReadRequired("Describe who you need (e.g. \"senior python dev, available next month\"): ");
        var max = ConsolePrompt.ReadStringWithDefault($"Max results [{DefaultMaxResults}]: ", DefaultMaxResults.ToString());
        var maxResults = int.TryParse(max, out var parsed) ? parsed : DefaultMaxResults;

        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("Contacting AI...");

        var result = await _skillMatcher.MatchAsync(new SkillMatchRequest(query, maxResults));
        ConsoleWriter.WriteLine();

        if (!result.IsSuccess)
        {
            ConsoleWriter.Error(result.Error);
            ConsoleWriter.Pause();
            return;
        }

        Render(result.Value!);
        ConsoleWriter.Pause();
    }

    private static void Render(SkillMatchResponse response)
    {
        ConsoleWriter.WriteLine($"Query: {response.Query}");
        ConsoleWriter.WriteLine($"Generated: {response.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC" + (response.IsLlmNarrative ? "  [LLM]" : "  [Deterministic]"));
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("Recommendation:");
        ConsoleWriter.WriteLine(response.Narrative);
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("Ranked candidates:");

        if (response.Candidates.Count == 0)
        {
            ConsoleWriter.WriteLine("(none)");
            return;
        }

        var rank = 1;
        foreach (var candidate in response.Candidates)
        {
            ConsoleWriter.WriteLine();
            ConsoleWriter.WriteLine(
                $"  #{rank++}  {candidate.EmployeeName} (Emp #{candidate.EmployeeId}, {candidate.Department}) — score {candidate.Score}");
            ConsoleWriter.WriteLine($"       Utilisation: {candidate.UtilisationPercent}%");
            var skills = candidate.AllSkills.Count == 0 ? "(none recorded)" : string.Join(", ", candidate.AllSkills);
            ConsoleWriter.WriteLine($"       Skills     : {skills}");
            ConsoleWriter.WriteLine($"       Reason     : {candidate.Reason}");
        }
    }
}
