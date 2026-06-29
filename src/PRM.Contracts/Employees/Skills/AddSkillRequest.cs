using PRM.Domain.Enums;

namespace PRM.Contracts.Employees.Skills;

public sealed record AddSkillRequest(
    string SkillName,
    SkillCategory Category,
    ProficiencyLevel Proficiency);
