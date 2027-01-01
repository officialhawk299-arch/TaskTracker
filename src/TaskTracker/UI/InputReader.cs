using System.Globalization;

namespace TaskTracker.UI;

/// <summary>The user typed "cancel" part way through a form.</summary>
public class InputCancelledException : Exception;

/// <summary>There is no more input to read, so the program should close.</summary>
public class InputEndedException : Exception;

/// <summary>
/// Asks questions and keeps asking until the answer is valid. It works with any reader and
/// writer, so tests can use text instead of a real keyboard.
/// </summary>
public class InputReader(TextReader input, TextWriter output)
{
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>Reads a line. If a current value is given, pressing Enter keeps it.</summary>
    public string ReadText(string question, string? current = null, int maxLength = int.MaxValue)
    {
        while (true)
        {
            string answer = Ask(question, current);
            if (answer.Length > maxLength)
                output.WriteLine($"  Please use {maxLength} characters or fewer. You typed {answer.Length}.");
            else if (answer.Length > 0)
                return answer;
            else if (current is not null)
                return current;
            else
                output.WriteLine("  Please type something.");
        }
    }

    public int ReadNumber(string question, int minimum, int maximum = int.MaxValue)
    {
        while (true)
        {
            if (int.TryParse(Ask(question), out int number) && number >= minimum && number <= maximum)
                return number;
            output.WriteLine(maximum == int.MaxValue
                ? $"  Please enter a whole number, {minimum} or more."
                : $"  Please enter a number from {minimum} to {maximum}.");
        }
    }

    public DateOnly ReadDate(string question, DateOnly? current = null)
    {
        while (true)
        {
            string answer = Ask($"{question} ({DateFormat})", current?.ToString(DateFormat, CultureInfo.InvariantCulture));
            if (answer.Length == 0 && current is not null)
                return current.Value;
            if (DateOnly.TryParseExact(answer, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
                return date;
            output.WriteLine("  Please enter a real date, for example 2027-01-31.");
        }
    }

    /// <summary>Shows every value of an enum as a numbered list and returns the one chosen.</summary>
    public T ReadChoice<T>(string question, T? current = null) where T : struct, Enum
    {
        T[] choices = Enum.GetValues<T>();
        string list = string.Join(", ", choices.Select((choice, index) => $"{index + 1}={choice}"));
        while (true)
        {
            string answer = Ask($"{question} [{list}]", current?.ToString());
            if (answer.Length == 0 && current is not null)
                return current.Value;
            if (int.TryParse(answer, out int number) && number >= 1 && number <= choices.Length)
                return choices[number - 1];
            output.WriteLine($"  Please enter a number from 1 to {choices.Length}.");
        }
    }

    public bool Confirm(string question) =>
        Ask($"{question} (y/n)").Equals("y", StringComparison.OrdinalIgnoreCase);

    private string Ask(string question, string? current = null)
    {
        output.Write(current is null ? $"{question}: " : $"{question} [now: {current}]: ");
        string answer = input.ReadLine()?.Trim() ?? throw new InputEndedException();
        if (answer.Equals("cancel", StringComparison.OrdinalIgnoreCase))
            throw new InputCancelledException();
        return answer;
    }
}
