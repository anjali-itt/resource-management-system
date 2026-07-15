using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Screens.Admin;

internal static class ProjectStatusPrompt
{
    public static ProjectStatus? Ask(bool includeCompleted)
    {
        while (true)
        {
            var line = includeCompleted
                ? "Status (1) PLANNED  (2) ACTIVE  (3) ON_HOLD  (4) COMPLETED  (0) Cancel: "
                : "Status (1) PLANNED  (2) ACTIVE  (3) ON_HOLD  (0) Cancel: ";
            var choice = ConsolePrompt.ReadInt(line);
            switch (choice)
            {
                case 0: return null;
                case 1: return ProjectStatus.PLANNED;
                case 2: return ProjectStatus.ACTIVE;
                case 3: return ProjectStatus.ON_HOLD;
                case 4 when includeCompleted: return ProjectStatus.COMPLETED;
                default: ConsoleWriter.Warn("Invalid choice."); break;
            }
        }
    }
}
