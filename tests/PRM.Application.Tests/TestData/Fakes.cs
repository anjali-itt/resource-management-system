using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Tests.TestData;

internal static class Fakes
{
    public static User AdminUser(int id = 1, bool active = true, bool forcePasswordChange = false) => new()
    {
        Id = id,
        FullName = "Admin User",
        Email = $"admin{id}@example.com",
        Username = $"admin{id}",
        PasswordHash = "hash",
        Role = UserRole.Admin,
        IsActive = active,
        ForcePasswordChange = forcePasswordChange,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
    };

    public static User ManagerUser(int id = 2, bool active = true) => new()
    {
        Id = id,
        FullName = $"Manager {id}",
        Email = $"manager{id}@example.com",
        Username = $"manager{id}",
        PasswordHash = "hash",
        Role = UserRole.Manager,
        IsActive = active,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
    };

    public static User EmployeeUser(int id = 3, bool active = true) => new()
    {
        Id = id,
        FullName = $"Employee {id}",
        Email = $"employee{id}@example.com",
        Username = $"employee{id}",
        PasswordHash = "hash",
        Role = UserRole.Employee,
        IsActive = active,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
    };

    public static Employee Employee(int id, int userId, string department = "Eng", EmployeeStatus status = EmployeeStatus.BENCH, int? managerUserId = null, bool active = true) => new()
    {
        Id = id,
        UserId = userId,
        Department = department,
        Designation = "Engineer",
        Status = status,
        ManagerUserId = managerUserId,
        IsActive = active,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
        User = EmployeeUser(userId),
    };

    public static Project Project(
        int id,
        int managerUserId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int totalStoryPoints = 100,
        ProjectStatus status = ProjectStatus.ACTIVE,
        ProjectHealth health = ProjectHealth.ON_TRACK,
        IEnumerable<Milestone>? milestones = null) => new()
    {
        Id = id,
        Name = $"Project {id}",
        Description = "desc",
        StartDate = startDate ?? DateTime.UtcNow.AddDays(-100),
        EndDate = endDate ?? DateTime.UtcNow.AddDays(100),
        Status = status,
        Health = health,
        ManagerUserId = managerUserId,
        TotalStoryPoints = totalStoryPoints,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
        Milestones = (milestones ?? Array.Empty<Milestone>()).ToList(),
    };

    public static Milestone Milestone(int id, int projectId, MilestoneStatus status, int storyPoints, DateTime? dueDate = null) => new()
    {
        Id = id,
        ProjectId = projectId,
        Title = $"Milestone {id}",
        DueDate = dueDate ?? DateTime.UtcNow.AddDays(30),
        Status = status,
        StoryPoints = storyPoints,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
    };

    public static Allocation Allocation(int id, int employeeId, int projectId, int utilisationPercent, DateTime fromDate, DateTime toDate, bool active = true) => new()
    {
        Id = id,
        EmployeeId = employeeId,
        ProjectId = projectId,
        UtilisationPercent = utilisationPercent,
        FromDate = fromDate,
        ToDate = toDate,
        IsActive = active,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
    };

    public static SystemConfiguration SystemConfig(
        int allocationCapPercent = 100,
        DayOfWeek deadlineDay = DayOfWeek.Monday,
        int amberThreshold = 70,
        int redThreshold = 40,
        LlmProvider provider = LlmProvider.NONE) => new()
    {
        Id = SystemConfiguration.SingletonId,
        AllocationCapPercent = allocationCapPercent,
        TimesheetDeadlineDayOfWeek = deadlineDay,
        ProjectHealthAmberThresholdPercent = amberThreshold,
        ProjectHealthRedThresholdPercent = redThreshold,
        LlmProvider = provider,
        LlmEndpoint = string.Empty,
        LlmModel = string.Empty,
        UpdatedAt = DateTime.UtcNow,
    };
}
