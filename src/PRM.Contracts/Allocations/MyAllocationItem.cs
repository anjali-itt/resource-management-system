namespace PRM.Contracts.Allocations;

public sealed record MyAllocationItem(
    int Id,
    int ProjectId,
    string ProjectName,
    int UtilisationPercent,
    DateTime FromDate,
    DateTime ToDate,
    bool IsActive);
