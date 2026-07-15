using PRM.Domain.Enums;

namespace PRM.Contracts.Projects.Milestones;

public sealed record UpdateMilestoneStatusRequest(MilestoneStatus Status);
