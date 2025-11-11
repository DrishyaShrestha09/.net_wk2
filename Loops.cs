using System;

namespace ConsoleApp
{
    class Loops
    {
        static void Main(string[] args)
        {
            // For Loop
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= number; i++)
            {
                sum += i;
            }
            Console.WriteLine("\nSum from 1 to " + number + " = " + sum);


            // While Loop
            Console.WriteLine("\nNumbers from 1 to 20 :");
            int j = 1;

            while (j <= 20)
            {
                if (j == 15)
                {
                    break;
                }

                if (j % 4 == 0)
                {
                    j++;
                    continue;
                }

                Console.WriteLine(j);
                j++;
            }


            // foreach loop
            int[] numbers = { 10, 20, 30, 40, 50 };
            int total = 0;

            foreach (int num in numbers)
            {
                total += num;
            }

            Console.WriteLine("\nSum of array elements: " + total);
        }
    }
}
