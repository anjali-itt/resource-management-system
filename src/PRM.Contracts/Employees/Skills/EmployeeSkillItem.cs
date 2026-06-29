using PRM.Domain.Enums;

namespace PRM.Contracts.Employees.Skills;

public sealed record EmployeeSkillItem(
    int SkillId,
    string SkillName,
    SkillCategory Category,
    ProficiencyLevel Proficiency);
