using System;

class Program
{
    // Method that accepts an array and a Func delegate
    static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int n in numbers)
        {
            if (condition(n))
            {
                Console.WriteLine(n);
            }
        }
    }

    static void Main()
    {
        int[] nums = { 2, 5, 12, 7, 20, 9, 14 };

        Console.WriteLine("Even Numbers:");
        ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("\nNumbers > 10:");
        ProcessNumbers(nums, n => n > 10);
    }
}
