using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public sealed class Milestone
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public int StoryPoints { get; set; }
    public MilestoneStatus Status { get; set; } = MilestoneStatus.NOT_STARTED;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Project? Project { get; set; }
}
