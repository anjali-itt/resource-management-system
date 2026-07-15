using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public sealed class EmployeeSkill
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int SkillId { get; set; }
    public ProficiencyLevel Proficiency { get; set; }

    public Employee? Employee { get; set; }
    public Skill? Skill { get; set; }
}
