using PRM.Domain.Enums;

namespace PRM.Contracts.Projects.Milestones;

public sealed record MilestoneItem(
    int Id,
    int ProjectId,
    string Title,
    DateTime DueDate,
    int StoryPoints,
    MilestoneStatus Status);
