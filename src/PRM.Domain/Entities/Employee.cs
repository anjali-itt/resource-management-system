using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public sealed class Employee
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Department { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public EmployeeStatus Status { get; set; } = EmployeeStatus.BENCH;
    public int? ManagerUserId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User? User { get; set; }
    public User? Manager { get; set; }
}
