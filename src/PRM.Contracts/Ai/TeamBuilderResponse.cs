namespace PRM.Contracts.Ai;

public sealed record TeamBuilderResponse(
    DateTime AvailableFromDate,
    IReadOnlyList<RoleAssignment> Filled,
    IReadOnlyList<RoleGap> Unfilled,
    DateTime GeneratedAtUtc);
