using System.Globalization;

namespace PRM.ConsoleApp.Ui;

internal static class DatePrompt
{
    public const string DisplayFormat = "dd-MM-yyyy";

    public static DateTime? Ask(string prompt)
    {
        while (true)
        {
            var input = ConsolePrompt.ReadString($"{prompt} (DD-MM-YYYY, blank to cancel): ").Trim();
            if (input.Length == 0) return null;
            if (TryParse(input, out var parsed)) return parsed;
            ConsoleWriter.Warn("Invalid date format. Use DD-MM-YYYY.");
        }
    }

    public static DateTime AskWithDefault(string prompt, DateTime defaultValue)
    {
        var formatted = defaultValue.ToString(DisplayFormat, CultureInfo.InvariantCulture);
        while (true)
        {
            var input = ConsolePrompt.ReadString($"{prompt}[{formatted}]: ").Trim();
            if (input.Length == 0) return defaultValue;
            if (TryParse(input, out var parsed)) return parsed;
            ConsoleWriter.Warn("Invalid date format. Use DD-MM-YYYY.");
        }
    }

    public static string Format(DateTime value) =>
        value.ToString(DisplayFormat, CultureInfo.InvariantCulture);

    private static bool TryParse(string input, out DateTime result) =>
        DateTime.TryParseExact(input, DisplayFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
}
