using System;
using System.ComponentModel;

class Program
{
    public static void Main(string[] args)
    {
        //Task 1
        Calculator calc = new Calculator();
        Console.WriteLine("Task 1");
        Console.WriteLine("Addition: " + calc.Addition(3, 4));
        Console.WriteLine("Subtraction: " + calc.Subtract(10, 4));
        Console.WriteLine("Multiplication: " + calc.Multiply(2.5, 3));
        Console.WriteLine("Division: " + calc.Divide(10, 2));

        calc.OddEven(7);

        //Task 2
        Console.WriteLine("\nTask 2");
        NullOperators nOpe = new NullOperators();
        nOpe.PerformNullChecks();
    }
}