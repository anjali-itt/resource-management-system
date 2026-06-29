using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Screens.Admin;

internal static class ProficiencyPrompt
{
    public static ProficiencyLevel? Ask()
    {
        while (true)
        {
            var choice = ConsolePrompt.ReadInt("Proficiency (1) Beginner  (2) Intermediate  (3) Advanced  (0) Cancel: ");
            switch (choice)
            {
                case 0: return null;
                case 1: return ProficiencyLevel.Beginner;
                case 2: return ProficiencyLevel.Intermediate;
                case 3: return ProficiencyLevel.Advanced;
                default: ConsoleWriter.Warn("Invalid choice."); break;
            }
        }
    }
}
