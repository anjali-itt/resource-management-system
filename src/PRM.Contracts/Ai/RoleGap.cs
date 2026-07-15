namespace PRM.Contracts.Ai;

public sealed record RoleGap(
    string RoleTitle,
    GapReason Reason,
    string Explanation,
    int? SoonestAvailableEmployeeId,
    string? SoonestAvailableEmployeeName,
    DateTime? SoonestAvailableFromDate);
