using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public sealed class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public SkillCategory Category { get; set; }
}
