using PRM.Contracts.Allocations;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Employee;

internal static class MyAllocationTableFormatter
{
    private const string ColumnSeparator = "  ";
    private const int IdWidth = 5;
    private const int ProjectWidth = 24;
    private const int UtilWidth = 6;
    private const int DateWidth = 12;
    private const int ActiveWidth = 7;

    public static string Header() =>
        $"{Column("ID", IdWidth)}{ColumnSeparator}" +
        $"{Column("Project", ProjectWidth)}{ColumnSeparator}" +
        $"{Column("Util%", UtilWidth)}{ColumnSeparator}" +
        $"{Column("From", DateWidth)}{ColumnSeparator}" +
        $"{Column("To", DateWidth)}{ColumnSeparator}" +
        $"{Column("Active", ActiveWidth)}";

    public static string Row(MyAllocationItem item) =>
        $"{Column(item.Id.ToString(), IdWidth)}{ColumnSeparator}" +
        $"{Column(item.ProjectName, ProjectWidth)}{ColumnSeparator}" +
        $"{Column(item.UtilisationPercent.ToString(), UtilWidth)}{ColumnSeparator}" +
        $"{Column(DatePrompt.Format(item.FromDate), DateWidth)}{ColumnSeparator}" +
        $"{Column(DatePrompt.Format(item.ToDate), DateWidth)}{ColumnSeparator}" +
        $"{Column(item.IsActive ? "yes" : "no", ActiveWidth)}";

    public static string Separator() =>
        new('-', IdWidth + ProjectWidth + UtilWidth + DateWidth + DateWidth + ActiveWidth + (ColumnSeparator.Length * 5));

    private static string Column(string value, int width) =>
        value.Length >= width ? value[..width] : value.PadRight(width);
}
