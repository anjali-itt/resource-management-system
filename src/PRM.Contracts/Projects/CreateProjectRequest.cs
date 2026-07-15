using PRM.Domain.Enums;

namespace PRM.Contracts.Projects;

public sealed record CreateProjectRequest(
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    ProjectStatus Status,
    int ManagerUserId,
    int TotalStoryPoints);
