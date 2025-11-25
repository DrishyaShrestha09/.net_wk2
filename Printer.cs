using System;

namespace ConsoleApp1
{
    public class Printer
    {
        // Overloaded method 1: Print string message
        public void Print(string message)
        {
            Console.WriteLine("Message: " + message);
        }

        // Overloaded method 2: Print integer number
        public void Print(int number)
        {
            Console.WriteLine("Number: " + number);
        }

        // Overloaded method 3: Print message multiple times
        public void Print(string message, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(message);
            }
        }
    }
}
