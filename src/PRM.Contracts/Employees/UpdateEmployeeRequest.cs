namespace PRM.Contracts.Employees;

public sealed record UpdateEmployeeRequest(
    string Department,
    string Designation);
