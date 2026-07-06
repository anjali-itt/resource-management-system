namespace PRM.Contracts.Ai;

public sealed record SkillMatchResponse(
    string Query,
    string Narrative,
    bool IsLlmNarrative,
    IReadOnlyList<SkillMatchCandidate> Candidates,
    DateTime GeneratedAtUtc);
