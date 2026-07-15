using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Screens.Admin;

internal static class SkillCategoryPrompt
{
    public static SkillCategory? Ask()
    {
        while (true)
        {
            var choice = ConsolePrompt.ReadInt("Category (1) Backend  (2) Frontend  (3) DevOps  (4) QA  (5) Other  (0) Cancel: ");
            switch (choice)
            {
                case 0: return null;
                case 1: return SkillCategory.Backend;
                case 2: return SkillCategory.Frontend;
                case 3: return SkillCategory.DevOps;
                case 4: return SkillCategory.QA;
                case 5: return SkillCategory.Other;
                default: ConsoleWriter.Warn("Invalid choice."); break;
            }
        }
    }
}
