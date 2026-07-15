using PRM.Contracts.Projects;
using PRM.ConsoleApp.Ui;

namespace PRM.ConsoleApp.Screens.Admin;

internal static class ProjectTableFormatter
{
    private const string ColumnSeparator = "  ";
    private const int IdWidth = 5;
    private const int NameWidth = 22;
    private const int ManagerWidth = 18;
    private const int EndDateWidth = 12;
    private const int StatusWidth = 10;
    private const int HealthWidth = 10;
    private const int StoryPointsWidth = 12;

    public static string Header() =>
        $"{Column("ID", IdWidth)}{ColumnSeparator}" +
        $"{Column("Name", NameWidth)}{ColumnSeparator}" +
        $"{Column("Manager", ManagerWidth)}{ColumnSeparator}" +
        $"{Column("End Date", EndDateWidth)}{ColumnSeparator}" +
        $"{Column("Status", StatusWidth)}{ColumnSeparator}" +
        $"{Column("Health", HealthWidth)}{ColumnSeparator}" +
        $"{Column("SP Done/Total", StoryPointsWidth)}";

    public static string Row(ProjectListItem item)
    {
        var sp = $"{item.StoryPointsDone}/{item.StoryPointsTotal}";
        return $"{Column(item.Id.ToString(), IdWidth)}{ColumnSeparator}" +
               $"{Column(item.Name, NameWidth)}{ColumnSeparator}" +
               $"{Column(item.ManagerName, ManagerWidth)}{ColumnSeparator}" +
               $"{Column(DatePrompt.Format(item.EndDate), EndDateWidth)}{ColumnSeparator}" +
               $"{Column(item.Status.ToString(), StatusWidth)}{ColumnSeparator}" +
               $"{Column(item.Health.ToString(), HealthWidth)}{ColumnSeparator}" +
               $"{Column(sp, StoryPointsWidth)}";
    }

    public static string Separator() =>
        new('-', IdWidth + NameWidth + ManagerWidth + EndDateWidth + StatusWidth + HealthWidth + StoryPointsWidth + (ColumnSeparator.Length * 6));

    private static string Column(string value, int width) =>
        value.Length >= width ? value[..width] : value.PadRight(width);
}
