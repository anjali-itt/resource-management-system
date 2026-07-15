namespace PRM.Contracts.Allocations;

public sealed record CreateAllocationRequest(
    int EmployeeId,
    int ProjectId,
    int UtilisationPercent,
    DateTime FromDate,
    DateTime ToDate);
