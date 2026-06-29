using PRM.Contracts.Allocations;

namespace PRM.ConsoleApp.Screens.Manager;

internal static class ResourceDashboardFormatter
{
    private const string ColumnSeparator = "  ";
    private const int IdWidth = 5;
    private const int NameWidth = 22;
    private const int DepartmentWidth = 14;
    private const int StatusWidth = 11;
    private const int UtilWidth = 6;
    private const int ProjectsWidth = 36;

    public static string Header() =>
        $"{Column("ID", IdWidth)}{ColumnSeparator}" +
        $"{Column("Name", NameWidth)}{ColumnSeparator}" +
        $"{Column("Department", DepartmentWidth)}{ColumnSeparator}" +
        $"{Column("Status", StatusWidth)}{ColumnSeparator}" +
        $"{Column("Util%", UtilWidth)}{ColumnSeparator}" +
        $"{Column("Projects (current)", ProjectsWidth)}";

    public static string Row(ResourceDashboardRow row)
    {
        var projects = row.ActiveProjects.Count == 0 ? "(none)" : string.Join(", ", row.ActiveProjects);
        return $"{Column(row.EmployeeId.ToString(), IdWidth)}{ColumnSeparator}" +
               $"{Column(row.EmployeeName, NameWidth)}{ColumnSeparator}" +
               $"{Column(row.Department, DepartmentWidth)}{ColumnSeparator}" +
               $"{Column(row.EmployeeStatus.ToString(), StatusWidth)}{ColumnSeparator}" +
               $"{Column(row.CurrentUtilisationPercent.ToString(), UtilWidth)}{ColumnSeparator}" +
               $"{Column(projects, ProjectsWidth)}";
    }

    public static string Separator() =>
        new('-', IdWidth + NameWidth + DepartmentWidth + StatusWidth + UtilWidth + ProjectsWidth + (ColumnSeparator.Length * 5));

    private static string Column(string value, int width) =>
        value.Length >= width ? value[..width] : value.PadRight(width);
}
