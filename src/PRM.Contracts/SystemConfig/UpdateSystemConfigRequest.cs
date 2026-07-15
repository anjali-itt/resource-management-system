using PRM.Domain.Enums;

namespace PRM.Contracts.SystemConfig;

public sealed record UpdateSystemConfigRequest(
    int AllocationCapPercent,
    DayOfWeek TimesheetDeadlineDayOfWeek,
    int ProjectHealthAmberThresholdPercent,
    int ProjectHealthRedThresholdPercent,
    LlmProvider LlmProvider,
    string LlmEndpoint,
    string LlmModel,
    string LlmApiKey);
