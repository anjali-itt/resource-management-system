using PRM.Domain.Enums;

namespace PRM.Contracts.Employees;

public sealed record EmployeeFilter(
    EmployeeStatus? Status = null,
    string? Department = null);
