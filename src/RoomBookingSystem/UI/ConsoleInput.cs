using System.Globalization;
using RoomBookingSystem.Exceptions;

namespace RoomBookingSystem.UI;

/// <summary>
/// Prompts the user and keeps asking until the value entered is valid.
/// Centralising this means no menu action has to repeat input validation, and
/// every prompt behaves the same way when something unusable is typed.
/// </summary>
public static class ConsoleInput
{
    /// <summary>
    /// Reads one line, treating a closed input stream as a reason to stop.
    /// Console.ReadLine returns null at end of input; without this check the
    /// prompt loops below would spin forever re-reading that null.
    /// </summary>
    private static string ReadLine()
    {
        var input = Console.ReadLine();

        if (input is null)
        {
            throw new EndOfInputException();
        }

        return input;
    }

    /// <summary>Reads a non-empty line of text.</summary>
    public static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("  This cannot be left blank. Please try again.");
        }
    }

    /// <summary>Reads a whole number inside an inclusive range.</summary>
    public static int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = ReadLine();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
            {
                if (value >= minimum && value <= maximum)
                {
                    return value;
                }

                Console.WriteLine($"  Please enter a number between {minimum} and {maximum}.");
            }
            else
            {
                Console.WriteLine("  That is not a whole number. Please try again.");
            }
        }
    }

    /// <summary>Reads a date in yyyy-MM-dd format.</summary>
    public static DateOnly ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = ReadLine().Trim();

            if (DateOnly.TryParseExact(
                    input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return date;
            }

            Console.WriteLine("  Please enter the date as yyyy-MM-dd, for example 2027-01-18.");
        }
    }

    /// <summary>Reads a time of day in HH:mm format.</summary>
    public static TimeOnly ReadTime(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = ReadLine().Trim();

            if (TimeOnly.TryParseExact(
                    input, "HH\\:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
            {
                return time;
            }

            Console.WriteLine("  Please enter the time as HH:mm using the 24-hour clock, for example 14:00.");
        }
    }

    /// <summary>
    /// Reads an optional comma-separated list, used for equipment requirements.
    /// An empty line means "nothing required".
    /// </summary>
    public static List<string> ReadOptionalList(string prompt)
    {
        Console.Write(prompt);
        var input = ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            return new List<string>();
        }

        return input
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
    }

    /// <summary>Waits for the user before redrawing the menu.</summary>
    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to return to the menu...");
        ReadLine();
    }
}
