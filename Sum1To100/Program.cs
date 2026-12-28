// Sum1To100 - adds every number from 1 to 100 and prints the total.
namespace Sum1To100;

internal static class Program
{
    private static void Main()
    {
        const int firstNumber = 1;
        const int lastNumber = 100;

        int total = 0;

        // Add each number in the range to the running total.
        for (int number = firstNumber; number <= lastNumber; number++)
        {
            total += number;
        }

        Console.WriteLine($"Sum of numbers from {firstNumber} to {lastNumber} = {total}");
    }
}
