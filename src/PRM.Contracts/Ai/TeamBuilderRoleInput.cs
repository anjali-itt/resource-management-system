namespace PRM.Contracts.Ai;

public sealed record TeamBuilderRoleInput(
    string Title,
    IReadOnlyList<RequiredSkillInput> RequiredSkills,
    int Quantity);
