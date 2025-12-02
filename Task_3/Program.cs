using System;

class Program
{
    static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (var num in numbers)
        {
            if (condition(num))
                Console.WriteLine(num);
        }
    }

    static void Main()
    {
        int[] nums = { 3, 6, 12, 9, 18, 4, 25, 7 };

        Console.WriteLine("Even Numbers:");
        ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("\nNumbers > 10:");
        ProcessNumbers(nums, n => n > 10);
    }
}
