namespace _01.BankCalculator.Presentation;

/// <summary>
/// Provides safe input validation and parsing for console applications.
/// </summary>
public static class InputValidator
{
    /// <summary>
    /// Reads a non-negative integer from console with validation and retry logic.
    /// </summary>
    public static int ReadNonNegativeInt(string prompt, int maxValue = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("❌ Input cannot be empty. Please try again.");
                continue;
            }

            if (!int.TryParse(input, out int value))
            {
                Console.WriteLine("❌ Invalid input. Please enter a valid number.");
                continue;
            }

            if (value < 0)
            {
                Console.WriteLine("❌ Value cannot be negative. Please enter a non-negative number.");
                continue;
            }

            if (value > maxValue)
            {
                Console.WriteLine($"❌ Value cannot exceed {maxValue}. Please try again.");
                continue;
            }

            return value;
        }
    }

    /// <summary>
    /// Reads a non-negative decimal from console with validation and retry logic.
    /// </summary>
    public static decimal ReadNonNegativeDecimal(string prompt, decimal maxValue = decimal.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                continue;
            }

            if (!decimal.TryParse(input, out decimal value))
            {
                Console.WriteLine("Invalid input. Please enter a valid decimal number.");
                continue;
            }

            if (value < 0)
            {
                Console.WriteLine("Value cannot be negative. Please enter a non-negative number.");
                continue;
            }

            if (value > maxValue)
            {
                Console.WriteLine($"Value cannot exceed {maxValue}. Please try again.");
                continue;
            }

            return value;
        }
    }

    /// <summary>
    /// Reads a yes/no answer from console.
    /// </summary>
    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please enter 'y' or 'n'.");
                continue;
            }

            if (input == "y" || input == "yes")
                return true;

            if (input == "n" || input == "no")
                return false;

            Console.WriteLine("Invalid input. Please enter 'y' for yes or 'n' for no.");
        }
    }

    /// <summary>
    /// Reads a choice from a range of valid options.
    /// </summary>
    public static int ReadChoice(string prompt, int minValue, int maxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine($"Input cannot be empty. Please enter a number between {minValue} and {maxValue}.");
                continue;
            }

            if (!int.TryParse(input, out int value))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                continue;
            }

            if (value < minValue || value > maxValue)
            {
                Console.WriteLine($"Invalid choice. Please enter a number between {minValue} and {maxValue}.");
                continue;
            }

            return value;
        }
    }
}

