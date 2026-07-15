using PRM.Contracts.SystemConfig;
using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Screens.Admin;

internal sealed class SystemConfigScreen
{
    private readonly ISystemConfigService _systemConfig;

    public SystemConfigScreen(ISystemConfigService systemConfig) => _systemConfig = systemConfig;

    public async Task RunAsync()
    {
        ConsoleWriter.ShowHeader("System Configuration");

        var current = await _systemConfig.GetAsync();
        if (!current.IsSuccess)
        {
            ConsoleWriter.Error(current.Error);
            ConsoleWriter.Pause();
            return;
        }

        RenderCurrent(current.Value!);
        ConsoleWriter.WriteLine();
        ConsoleWriter.WriteLine("Press Enter on any prompt to keep the current value.");
        ConsoleWriter.WriteLine();

        var updated = PromptForUpdate(current.Value!);
        var result = await _systemConfig.UpdateAsync(updated);

        ConsoleWriter.WriteLine();
        if (result.IsSuccess)
        {
            ConsoleWriter.Success("System configuration updated.");
            RenderCurrent(result.Value!);
        }
        else
        {
            ConsoleWriter.Error(result.Error);
        }
        ConsoleWriter.Pause();
    }

    private static void RenderCurrent(SystemConfigDto config)
    {
        ConsoleWriter.WriteLine($"Allocation Cap (%)            : {config.AllocationCapPercent}");
        ConsoleWriter.WriteLine($"Timesheet Deadline Day        : {config.TimesheetDeadlineDayOfWeek}");
        ConsoleWriter.WriteLine($"Project Health Amber (%)      : {config.ProjectHealthAmberThresholdPercent}");
        ConsoleWriter.WriteLine($"Project Health Red (%)        : {config.ProjectHealthRedThresholdPercent}");
        ConsoleWriter.WriteLine($"LLM Provider                  : {config.LlmProvider}");
        ConsoleWriter.WriteLine($"LLM Endpoint                  : {config.LlmEndpoint}");
        ConsoleWriter.WriteLine($"LLM Model                     : {config.LlmModel}");
        ConsoleWriter.WriteLine($"LLM API Key                   : {MaskSecret(config.LlmApiKey)}");
        ConsoleWriter.WriteLine($"Last Updated (UTC)            : {config.UpdatedAt:yyyy-MM-dd HH:mm}");
    }

    private static UpdateSystemConfigRequest PromptForUpdate(SystemConfigDto current) =>
        new(
            ReadIntWithDefault("Allocation Cap (%)            ", current.AllocationCapPercent),
            ReadDayOfWeekWithDefault("Timesheet Deadline Day        ", current.TimesheetDeadlineDayOfWeek),
            ReadIntWithDefault("Project Health Amber (%)      ", current.ProjectHealthAmberThresholdPercent),
            ReadIntWithDefault("Project Health Red (%)        ", current.ProjectHealthRedThresholdPercent),
            ReadLlmProviderWithDefault("LLM Provider                  ", current.LlmProvider),
            ConsolePrompt.ReadStringWithDefault("LLM Endpoint                  : ", current.LlmEndpoint),
            ConsolePrompt.ReadStringWithDefault("LLM Model                     : ", current.LlmModel),
            ConsolePrompt.ReadStringWithDefault($"LLM API Key [{MaskSecret(current.LlmApiKey)}]     : ", current.LlmApiKey));

    private static string MaskSecret(string value)
    {
        if (string.IsNullOrEmpty(value)) return "(none)";
        if (value.Length <= 4) return new string('*', value.Length);
        return new string('*', value.Length - 4) + value[^4..];
    }

    private static int ReadIntWithDefault(string label, int defaultValue)
    {
        while (true)
        {
            var raw = ConsolePrompt.ReadStringWithDefault($"{label}: ", defaultValue.ToString());
            if (int.TryParse(raw, out var parsed))
                return parsed;
            ConsoleWriter.Warn("Please enter a valid integer.");
        }
    }

    private static DayOfWeek ReadDayOfWeekWithDefault(string label, DayOfWeek defaultValue)
    {
        while (true)
        {
            var raw = ConsolePrompt.ReadStringWithDefault($"{label}: ", defaultValue.ToString());
            if (Enum.TryParse<DayOfWeek>(raw, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
                return parsed;
            ConsoleWriter.Warn("Please enter a day name (Monday, Tuesday, ...).");
        }
    }

    private static LlmProvider ReadLlmProviderWithDefault(string label, LlmProvider defaultValue)
    {
        while (true)
        {
            var raw = ConsolePrompt.ReadStringWithDefault($"{label} (NONE / OLLAMA_GEMMA / GEMINI): ", defaultValue.ToString());
            if (Enum.TryParse<LlmProvider>(raw, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
                return parsed;
            ConsoleWriter.Warn("Please enter NONE, OLLAMA_GEMMA, or GEMINI.");
        }
    }
}
