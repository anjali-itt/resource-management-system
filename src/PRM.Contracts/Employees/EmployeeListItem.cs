using PRM.Domain.Enums;

namespace PRM.Contracts.Employees;

public sealed record EmployeeListItem(
    int Id,
    int UserId,
    string FullName,
    string Department,
    EmployeeStatus Status,
    bool IsActive);
