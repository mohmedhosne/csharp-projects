// Calculator - a small console calculator for +, -, * and / that handles division by zero.
namespace Calculator;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Simple calculator: + - * /");

        double? left = ReadNumber("First number: ");
        if (left is null)
        {
            return;
        }

        string? operation = ReadOperator();
        if (operation is null)
        {
            return;
        }

        double? right = ReadNumber("Second number: ");
        if (right is null)
        {
            return;
        }

        double? result = Calculate(left.Value, operation, right.Value);

        // A null result means the input could not be calculated; the reason is already printed.
        if (result is null)
        {
            return;
        }

        Console.WriteLine($"{left.Value} {operation} {right.Value} = {result.Value}");
    }

    // Applies the chosen operation. Returns null for an unknown operator or division by zero.
    private static double? Calculate(double left, string operation, double right)
    {
        switch (operation)
        {
            case "+":
                return left + right;
            case "-":
                return left - right;
            case "*":
                return left * right;
            case "/":
                if (right == 0)
                {
                    Console.WriteLine("Error: cannot divide by zero.");
                    return null;
                }

                return left / right;
            default:
                Console.WriteLine($"Error: unknown operator '{operation}'. Use + - * /.");
                return null;
        }
    }

    // Reads a number, asking again until the input is valid.
    // Returns null when there is no more input (for example when the input is piped in).
    private static double? ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (input is null)
            {
                Console.WriteLine();
                Console.WriteLine("No more input. Exiting.");
                return null;
            }

            if (double.TryParse(input, out double value))
            {
                return value;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }

    // Reads one of the four supported operators, asking again until the input is valid.
    // Returns null when there is no more input.
    private static string? ReadOperator()
    {
        string[] allowedOperators = { "+", "-", "*", "/" };

        while (true)
        {
            Console.Write("Operator (+ - * /): ");
            string? input = Console.ReadLine()?.Trim();

            if (input is null)
            {
                Console.WriteLine();
                Console.WriteLine("No more input. Exiting.");
                return null;
            }

            if (Array.IndexOf(allowedOperators, input) >= 0)
            {
                return input;
            }

            Console.WriteLine("Please enter +, -, * or /.");
        }
    }
}
