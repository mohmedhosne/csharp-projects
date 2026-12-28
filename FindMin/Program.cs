// FindMin - stores an array of numbers, finds the smallest one and prints it.
namespace FindMin;

internal static class Program
{
    private static void Main()
    {
        int[] numbers = { 42, 17, 93, 8, 56, 23, 71 };

        // Start with the first value, then keep the smallest seen so far.
        int smallest = numbers[0];

        foreach (int number in numbers)
        {
            if (number < smallest)
            {
                smallest = number;
            }
        }

        Console.WriteLine("Numbers: " + string.Join(", ", numbers));
        Console.WriteLine($"Smallest number = {smallest}");
    }
}
