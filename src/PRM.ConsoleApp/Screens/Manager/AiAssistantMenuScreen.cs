using Microsoft.Extensions.DependencyInjection;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Manager;

internal sealed class AiAssistantMenuScreen
{
    private readonly IServiceProvider _serviceProvider;

    public AiAssistantMenuScreen(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleWriter.ShowHeader("AI Assistant");
            ConsoleWriter.WriteLine("1. Skill Matcher (natural language)");
            ConsoleWriter.WriteLine("2. Project Risk Summary");
            ConsoleWriter.WriteLine("3. Team Builder (multi-role)");
            ConsoleWriter.WriteLine("4. Back");
            ConsoleWriter.WriteLine();

            var choice = ConsolePrompt.ReadInt("Enter option: ");
            switch (choice)
            {
                case 1:
                    await _serviceProvider.GetRequiredService<SkillMatcherScreen>().RunAsync();
                    break;
                case 2:
                    await _serviceProvider.GetRequiredService<RiskSummaryScreen>().RunAsync();
                    break;
                case 3:
                    await _serviceProvider.GetRequiredService<TeamBuilderScreen>().RunAsync();
                    break;
                case 4:
                    return;
                default:
                    ConsoleWriter.Warn("Invalid option.");
                    ConsoleWriter.Pause();
                    break;
            }
        }
    }
}
