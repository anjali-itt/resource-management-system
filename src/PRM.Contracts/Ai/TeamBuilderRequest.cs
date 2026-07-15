namespace PRM.Contracts.Ai;

public sealed record TeamBuilderRequest(
    IReadOnlyList<TeamBuilderRoleInput> Roles,
    DateTime? AvailableFromDate);
