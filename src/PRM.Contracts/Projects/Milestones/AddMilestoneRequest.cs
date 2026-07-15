namespace PRM.Contracts.Projects.Milestones;

public sealed record AddMilestoneRequest(
    string Title,
    DateTime DueDate,
    int StoryPoints);
