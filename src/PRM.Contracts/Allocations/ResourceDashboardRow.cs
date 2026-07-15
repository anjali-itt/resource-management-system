using PRM.Domain.Enums;

namespace PRM.Contracts.Allocations;

public sealed record ResourceDashboardRow(
    int EmployeeId,
    string EmployeeName,
    string Department,
    EmployeeStatus EmployeeStatus,
    int CurrentUtilisationPercent,
    IReadOnlyList<string> ActiveProjects);
