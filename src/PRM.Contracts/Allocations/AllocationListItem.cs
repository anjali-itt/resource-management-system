namespace PRM.Contracts.Allocations;

public sealed record AllocationListItem(
    int Id,
    int EmployeeId,
    string EmployeeName,
    int ProjectId,
    string ProjectName,
    int UtilisationPercent,
    DateTime FromDate,
    DateTime ToDate,
    bool IsActive);
