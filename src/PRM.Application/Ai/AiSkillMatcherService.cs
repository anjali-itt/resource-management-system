using System.Text;
using System.Text.RegularExpressions;
using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Ai;
using PRM.Contracts.Common;
using PRM.Domain.Entities;

namespace PRM.Application.Ai;

public sealed class AiSkillMatcherService : IAiSkillMatcherService
{
    private const int MinResults = 1;
    private const int MaxResultsCap = 20;
    private const int DefaultMaxResults = 5;

    private readonly IEmployeeRepository _employees;
    private readonly IEmployeeSkillRepository _employeeSkills;
    private readonly IAllocationRepository _allocations;
    private readonly ILlmClientFactory _llmFactory;

    public AiSkillMatcherService(
        IEmployeeRepository employees,
        IEmployeeSkillRepository employeeSkills,
        IAllocationRepository allocations,
        ILlmClientFactory llmFactory)
    {
        _employees = employees;
        _employeeSkills = employeeSkills;
        _allocations = allocations;
        _llmFactory = llmFactory;
    }

    public async Task<Result<SkillMatchResponse>> MatchAsync(SkillMatchRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
            return Result<SkillMatchResponse>.Failure("Query cannot be empty.");

        var maxResults = Math.Clamp(request.MaxResults <= 0 ? DefaultMaxResults : request.MaxResults, MinResults, MaxResultsCap);
        var query = request.Query.Trim();
        var keywords = ExtractKeywords(query);

        var employees = (await _employees.ListAllAsync(cancellationToken))
            .Where(e => e.IsActive)
            .ToList();
        if (employees.Count == 0)
            return Result<SkillMatchResponse>.Success(
                new SkillMatchResponse(query, "No active employees available.", IsLlmNarrative: false, Array.Empty<SkillMatchCandidate>(), DateTime.UtcNow));

        var employeeIds = employees.Select(e => e.Id).ToList();
        var allSkills = await _employeeSkills.ListAllAsync(cancellationToken);
        var skillsByEmployee = allSkills.ToLookup(s => s.EmployeeId);
        var allocations = await _allocations.ListActiveForEmployeesAsync(employeeIds, cancellationToken);

        var today = DateTime.UtcNow.Date;
        var utilByEmployee = allocations
            .Where(a => a.FromDate.Date <= today && a.ToDate.Date >= today)
            .GroupBy(a => a.EmployeeId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.UtilisationPercent));

        var candidates = employees
            .Select(e => BuildCandidate(e, skillsByEmployee[e.Id].ToList(), UtilFor(utilByEmployee, e.Id), keywords))
            .OrderByDescending(c => c.Score)
            .Take(maxResults)
            .ToList();

        var narrative = BuildFallbackNarrative(query, candidates);
        var isLlmNarrative = false;

        var llm = await _llmFactory.GetActiveAsync(cancellationToken);
        if (llm.IsAvailable)
        {
            var prompt = BuildPrompt(query, candidates);
            var llmResult = await llm.CompleteAsync(prompt, cancellationToken);
            if (llmResult.IsSuccess)
            {
                narrative = llmResult.Value!;
                isLlmNarrative = true;
            }
        }

        return Result<SkillMatchResponse>.Success(
            new SkillMatchResponse(query, narrative, isLlmNarrative, candidates, DateTime.UtcNow));
    }

    private static int UtilFor(Dictionary<int, int> map, int employeeId) =>
        map.TryGetValue(employeeId, out var v) ? v : 0;

    private static SkillMatchCandidate BuildCandidate(
        Employee employee,
        IReadOnlyList<EmployeeSkill> employeeSkills,
        int utilisationPercent,
        IReadOnlyList<string> keywords)
    {
        var allSkillNames = employeeSkills
            .Select(s => s.Skill?.Name ?? string.Empty)
            .Where(n => n.Length > 0)
            .ToList();

        var matchedSkills = allSkillNames
            .Where(name => keywords.Any(kw => name.Contains(kw, StringComparison.OrdinalIgnoreCase)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var proficiencyBonus = employeeSkills
            .Where(s => matchedSkills.Contains(s.Skill?.Name ?? string.Empty, StringComparer.OrdinalIgnoreCase))
            .Sum(s => (int)s.Proficiency * 10);

        var availabilityScore = 100 - utilisationPercent;
        var score = matchedSkills.Count * 100 + proficiencyBonus + availabilityScore;

        var reason = matchedSkills.Count == 0
            ? $"No direct skill match, {utilisationPercent}% utilised."
            : $"Matches {matchedSkills.Count} skill(s) [{string.Join(", ", matchedSkills)}], currently {utilisationPercent}% utilised.";

        return new SkillMatchCandidate(
            employee.Id,
            employee.User?.FullName ?? $"Employee #{employee.Id}",
            employee.Department,
            utilisationPercent,
            matchedSkills,
            allSkillNames,
            score,
            reason);
    }

    private static IReadOnlyList<string> ExtractKeywords(string query)
    {
        var tokens = Regex.Matches(query, "[A-Za-z][A-Za-z0-9+#.-]{1,}")
            .Select(m => m.Value)
            .Where(t => !StopWords.Contains(t.ToLowerInvariant()))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        return tokens;
    }

    private static string BuildPrompt(string query, IReadOnlyList<SkillMatchCandidate> candidates)
    {
        var builder = new StringBuilder();
        builder.AppendLine("You are a resourcing assistant. Given a natural-language staffing query and a shortlist of pre-ranked candidates, produce a 2–3 sentence plain English recommendation naming the top 1–2 candidates and briefly justifying why. Do not use markdown or bullet points.");
        builder.AppendLine();
        builder.AppendLine($"Query: {query}");
        builder.AppendLine();
        builder.AppendLine("Candidates (already ranked by skill match + availability):");
        foreach (var c in candidates)
        {
            var skills = c.AllSkills.Count == 0 ? "(no skills recorded)" : string.Join(", ", c.AllSkills);
            builder.AppendLine($"- {c.EmployeeName} (#{c.EmployeeId}, {c.Department}, {c.UtilisationPercent}% utilised) — skills: {skills}");
        }

        return builder.ToString();
    }

    private static string BuildFallbackNarrative(string query, IReadOnlyList<SkillMatchCandidate> candidates)
    {
        if (candidates.Count == 0)
            return $"No candidates matched \"{query}\".";

        var top = candidates[0];
        return top.MatchedSkills.Count == 0
            ? $"No direct skill matches for \"{query}\". Best availability candidate is {top.EmployeeName} at {top.UtilisationPercent}% utilised."
            : $"Top match for \"{query}\" is {top.EmployeeName} — {top.Reason}";
    }

    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "an", "and", "or", "the", "for", "with", "who", "need", "needs", "looking",
        "someone", "person", "developer", "dev", "engineer", "in", "on", "of", "to",
        "is", "at", "any", "some", "have", "has", "next", "week", "month", "quarter",
    };
}
