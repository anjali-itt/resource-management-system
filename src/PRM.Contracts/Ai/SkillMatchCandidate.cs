namespace PRM.Contracts.Ai;

public sealed record SkillMatchCandidate(
    int EmployeeId,
    string EmployeeName,
    string Department,
    int UtilisationPercent,
    IReadOnlyList<string> MatchedSkills,
    IReadOnlyList<string> AllSkills,
    int Score,
    string Reason);
