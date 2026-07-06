namespace PRM.Contracts.Ai;

public sealed record RoleAssignment(
    string RoleTitle,
    int EmployeeId,
    string EmployeeName,
    string Department,
    int CurrentUtilisationPercent,
    IReadOnlyList<string> MatchedSkills,
    string Reason);
