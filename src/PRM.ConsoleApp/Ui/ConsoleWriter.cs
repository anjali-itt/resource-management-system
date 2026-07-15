namespace PRM.ConsoleApp.Ui;

internal static class ConsoleWriter
{
    private const string Divider = "================================================";

    public static void WriteLine(string text = "") => Console.WriteLine(text);
    public static void Write(string text) => Console.Write(text);

    public static void ShowAppBanner()
    {
        Console.Clear();
        WriteLine(Divider);
        WriteLine("    PROJECT & RESOURCE MANAGEMENT TOOL");
        WriteLine("    Learn & Code – Final Project");
        WriteLine(Divider);
        WriteLine();
    }

    public static void ShowHeader(string title)
    {
        Console.Clear();
        WriteLine(Divider);
        WriteLine($"    {title.ToUpperInvariant()}");
        WriteLine(Divider);
        WriteLine();
    }

    public static void Success(string message) => WriteColored(message, ConsoleColor.Green);
    public static void Warn(string message) => WriteColored(message, ConsoleColor.Yellow);
    public static void Error(string message) => WriteColored(message, ConsoleColor.Red);

    public static void Pause(string message = "Press any key to continue...")
    {
        WriteLine();
        Write(message);
        Console.ReadKey(intercept: true);
        WriteLine();
    }

    private static void WriteColored(string message, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = previous;
    }
}
