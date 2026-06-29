using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public sealed class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.PLANNED;
    public int ManagerUserId { get; set; }
    public int TotalStoryPoints { get; set; }
    public ProjectHealth Health { get; set; } = ProjectHealth.ON_TRACK;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User? Manager { get; set; }
    public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
}
