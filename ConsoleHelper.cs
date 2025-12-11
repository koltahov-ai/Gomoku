namespace Gomoku;

public static class ConsoleHelper
{
    // Writes a message in a specific color
    public static void WriteColored(string message, ConsoleColor color = ConsoleColor.Gray)
    {
        var originalColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write(message);
        Console.ForegroundColor = originalColor;
    }

    // Writes a message in a specific color and moves to the next line
    public static void WriteLineColored(string message, ConsoleColor color = ConsoleColor.Gray)
    {
        var originalColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = originalColor;
    }

    // Writes a message in a specific color and waits for a key press
    public static void WriteLineColoredWithReadKey(string message, ConsoleColor color = ConsoleColor.Gray)
    {
        WriteLineColored(message, color);
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
    }

    // Clears the console and optionally displays a header
    public static void ClearWithHeader(string header = "")
    {
        Console.Clear();
        if (!string.IsNullOrEmpty(header))
        {
            WriteLineColored(header, ConsoleColor.Cyan);
            Console.WriteLine(new string('-', header.Length));
        }
    }
}
