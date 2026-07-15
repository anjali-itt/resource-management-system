using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Screens.Admin;

internal static class MilestoneStatusPrompt
{
    public static MilestoneStatus? Ask()
    {
        while (true)
        {
            var choice = ConsolePrompt.ReadInt(
                "Status (1) NOT_STARTED  (2) IN_PROGRESS  (3) DONE  (0) Cancel: ");
            switch (choice)
            {
                case 0: return null;
                case 1: return MilestoneStatus.NOT_STARTED;
                case 2: return MilestoneStatus.IN_PROGRESS;
                case 3: return MilestoneStatus.DONE;
                default: ConsoleWriter.Warn("Invalid choice."); break;
            }
        }
    }
}
