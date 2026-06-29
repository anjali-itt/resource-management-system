using PRM.ConsoleApp.Ui;
using PRM.Domain.Enums;

namespace PRM.ConsoleApp.Screens.Admin;

internal static class RolePrompt
{
    public static UserRole? Ask()
    {
        while (true)
        {
            var choice = ConsolePrompt.ReadInt("Role (1) Admin  (2) Manager  (3) Employee: ");
            switch (choice)
            {
                case 1: return UserRole.Admin;
                case 2: return UserRole.Manager;
                case 3: return UserRole.Employee;
                case 0: return null;
                default:
                    ConsoleWriter.Warn("Invalid choice. Enter 1, 2, or 3 (0 to cancel).");
                    break;
            }
        }
    }
}
