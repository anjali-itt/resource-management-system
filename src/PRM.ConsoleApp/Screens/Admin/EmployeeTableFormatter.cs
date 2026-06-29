using PRM.Contracts.Employees;

namespace PRM.ConsoleApp.Screens.Admin;

internal static class EmployeeTableFormatter
{
    private const string ColumnSeparator = "  ";
    private const int IdWidth = 5;
    private const int NameWidth = 20;
    private const int DepartmentWidth = 14;
    private const int StatusWidth = 10;

    public static string Header() =>
        $"{Column("ID", IdWidth)}{ColumnSeparator}{Column("Name", NameWidth)}{ColumnSeparator}{Column("Department", DepartmentWidth)}{ColumnSeparator}{Column("Status", StatusWidth)}";

    public static string Row(EmployeeListItem item)
    {
        var status = item.IsActive ? item.Status.ToString() : "INACTIVE";
        var department = string.IsNullOrWhiteSpace(item.Department) ? "(unset)" : item.Department;
        return $"{Column(item.Id.ToString(), IdWidth)}{ColumnSeparator}" +
               $"{Column(item.FullName, NameWidth)}{ColumnSeparator}" +
               $"{Column(department, DepartmentWidth)}{ColumnSeparator}" +
               $"{Column(status, StatusWidth)}";
    }

    public static string Separator() =>
        new('-', IdWidth + NameWidth + DepartmentWidth + StatusWidth + (ColumnSeparator.Length * 3));

    private static string Column(string value, int width) =>
        value.Length >= width ? value[..width] : value.PadRight(width);
}
