// FindMax - stores an array of numbers, finds the largest one and prints it.
namespace FindMax;

internal static class Program
{
    private static void Main()
    {
        int[] numbers = { 42, 17, 93, 8, 56, 23, 71 };

        // Start with the first value, then keep the largest seen so far.
        int largest = numbers[0];

        foreach (int number in numbers)
        {
            if (number > largest)
            {
                largest = number;
            }
        }

        Console.WriteLine("Numbers: " + string.Join(", ", numbers));
        Console.WriteLine($"Largest number = {largest}");
    }
}
