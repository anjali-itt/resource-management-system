using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public sealed class SystemConfiguration
{
    public const int SingletonId = 1;

    public int Id { get; set; } = SingletonId;
    public int AllocationCapPercent { get; set; }
    public DayOfWeek TimesheetDeadlineDayOfWeek { get; set; }
    public int ProjectHealthAmberThresholdPercent { get; set; }
    public int ProjectHealthRedThresholdPercent { get; set; }
    public LlmProvider LlmProvider { get; set; } = LlmProvider.NONE;
    public string LlmEndpoint { get; set; } = string.Empty;
    public string LlmModel { get; set; } = string.Empty;
    public string LlmApiKey { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
