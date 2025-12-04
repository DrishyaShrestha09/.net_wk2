using System;

namespace ConsoleApp1
{
    class BuiltInDelegates
    {
        static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int num in numbers)
            {
                if (condition(num))
                {
                    Console.WriteLine(num);
                }
            }
        }

        static void Main(string[] args)
        {
            int[] numbers = { 3, 6, 12, 18, 7, 21, 4, 9 };

            Console.WriteLine("Even Numbers:");
            ProcessNumbers(numbers, n => n % 2 == 0);

            Console.WriteLine("\nNumbers Greater Than 10:");
            ProcessNumbers(numbers, n => n > 10);
        }
    }
}
