using PRM.Domain.Enums;

namespace PRM.Contracts.Employees;

public sealed record EmployeeDetail(
    int Id,
    int UserId,
    string Username,
    string FullName,
    string Email,
    string Department,
    string Designation,
    EmployeeStatus Status,
    bool IsActive,
    int? ManagerUserId,
    string? ManagerName);
