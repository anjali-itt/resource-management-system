using PRM.Contracts.Users;

namespace PRM.ConsoleApp.Screens.Admin;

internal static class UserTableFormatter
{
    private const string ColumnSeparator = "  ";
    private const int IdWidth = 5;
    private const int UsernameWidth = 18;
    private const int RoleWidth = 10;
    private const int StatusWidth = 8;

    public static string Header() =>
        $"{Column("ID", IdWidth)}{ColumnSeparator}{Column("Username", UsernameWidth)}{ColumnSeparator}{Column("Role", RoleWidth)}{ColumnSeparator}{Column("Status", StatusWidth)}";

    public static string Row(UserListItem user) =>
        $"{Column(user.Id.ToString(), IdWidth)}{ColumnSeparator}" +
        $"{Column(user.Username, UsernameWidth)}{ColumnSeparator}" +
        $"{Column(user.Role.ToString().ToUpperInvariant(), RoleWidth)}{ColumnSeparator}" +
        $"{Column(user.IsActive ? "Active" : "Inactive", StatusWidth)}";

    public static string Separator() => new('-', IdWidth + UsernameWidth + RoleWidth + StatusWidth + (ColumnSeparator.Length * 3));

    private static string Column(string value, int width) =>
        value.Length >= width ? value[..width] : value.PadRight(width);
}
