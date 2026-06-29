namespace PRM.Contracts.Employees;

public sealed record AssignManagerRequest(int EmployeeUserId, int ManagerUserId);
