using System;

namespace ConsoleApp1
{
    class If_else
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Your Age: ");
            if (int.TryParse(Console.ReadLine(), out int age))
            {
                if (age < 13)
                {
                    Console.WriteLine("You are a child.");
                }
                else if (age >= 13 && age <=19)
                {
                    Console.WriteLine("You are a teenager.");
                }
                else
                {
                    Console.WriteLine("You are adult.");
                }
            }
            
        }
    }
}