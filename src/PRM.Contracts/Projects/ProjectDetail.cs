using PRM.Domain.Enums;

namespace PRM.Contracts.Projects;

public sealed record ProjectDetail(
    int Id,
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    ProjectStatus Status,
    int ManagerUserId,
    string ManagerName,
    int TotalStoryPoints,
    int StoryPointsDone);
