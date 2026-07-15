using System.Text;

namespace PRM.ConsoleApp.Ui;

internal static class ConsolePrompt
{
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            var value = ReadString(prompt);
            if (!string.IsNullOrWhiteSpace(value))
                return value;

            ConsoleWriter.Warn("This field is required.");
        }
    }

    public static string ReadStringWithDefault(string prompt, string defaultValue)
    {
        var displayed = string.IsNullOrEmpty(defaultValue) ? "" : defaultValue;
        Console.Write($"{prompt}[{displayed}]: ");
        var input = Console.ReadLine()?.Trim() ?? string.Empty;
        return input.Length == 0 ? defaultValue : input;
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            var raw = ReadString(prompt);
            if (int.TryParse(raw, out var parsed))
                return parsed;

            ConsoleWriter.Warn("Please enter a valid number.");
        }
    }

    public static string ReadPassword(string prompt)
    {
        Console.Write(prompt);

        var buffer = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return buffer.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (buffer.Length == 0) continue;
                buffer.Length--;
                Console.Write("\b \b");
                continue;
            }

            if (char.IsControl(key.KeyChar)) continue;

            buffer.Append(key.KeyChar);
            Console.Write('*');
        }
    }
}
