using PRM.Domain.Enums;

namespace PRM.Contracts.Projects;

public sealed record ProjectListItem(
    int Id,
    string Name,
    string ManagerName,
    DateTime EndDate,
    ProjectStatus Status,
    ProjectHealth Health,
    int StoryPointsDone,
    int StoryPointsTotal);
