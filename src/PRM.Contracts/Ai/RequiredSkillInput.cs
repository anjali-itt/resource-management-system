using PRM.Domain.Enums;

namespace PRM.Contracts.Ai;

public sealed record RequiredSkillInput(string SkillName, ProficiencyLevel MinProficiency);
