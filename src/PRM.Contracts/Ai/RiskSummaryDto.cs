namespace PRM.Contracts.Ai;

public sealed record RiskSummaryDto(
    int ProjectId,
    string ProjectName,
    string Summary,
    bool IsFallback,
    DateTime GeneratedAtUtc);
