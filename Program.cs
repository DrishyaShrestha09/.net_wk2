using System;
using System.ComponentModel;
using consoleapp1;

class Program
{
    public static void Main(string[] args)
    {
        // //Task 1
        // Calculator calc = new Calculator();
        // Console.WriteLine("Task 1");
        // Console.WriteLine("Addition: " + calc.Addition(3, 4));
        // Console.WriteLine("Subtraction: " + calc.Subtract(10, 4));
        // Console.WriteLine("Multiplication: " + calc.Multiply(2.5, 3));
        // Console.WriteLine("Division: " + calc.Divide(10, 2));

        // calc.OddEven(7);

        // //Task 2
        // Console.WriteLine("\nTask 2");
        // NullOperators nOpe = new NullOperators();
        // nOpe.PerformNullChecks();

        // Week 4
        // Task 1
        Student s1 = new Student();
        Student s2 = new Student();

       
        s1.name = "Ridan";
        s1.age = 18;
        s1.address = "Itahari";

        s2.name = "Drishya";
        s2.age = 20;
        s2.address = "Itahari";

       
        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        
        Console.WriteLine("\nStudent 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

       
        Console.WriteLine("\nSchool Name (Static Field): " + Student.schoolName);

        // week 4 Task 2
        Calculators calc = new Calculators();
        calc.PrintWelcome();

        int resultAdd = calc.Add(5, 7);
        Console.WriteLine("Addition Result: " + resultAdd);

        int resultMul1 = calc.Multiply(4, 3);
        Console.WriteLine("Multiplication Result (4 * 3): " + resultMul1);

        int resultMul2 = calc.Multiply(10);
        Console.WriteLine("Multiplication Result (10 * default=1): " + resultMul2);

        ParameterDemo pd = new ParameterDemo();

        int value = 5;
        pd.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

        pd.GetFullName(out string fullName);
        Console.WriteLine("Full Name: " + fullName);

        int total = pd.SumAll(2, 4, 6, 8);
        Console.WriteLine("Sum of all numbers: " + total);

        // Week 4 Task 4
        // Object using default constructor
        Player p1 = new Player();
        Console.WriteLine("\nPlayer 1 Details:");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

        // Object using parameterized constructor
        Player p2 = new Player("Ridan", 5, 100);
        Console.WriteLine("\nPlayer 2 Details:");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);

        // Week 4 Task 5
        // ENUM Part
        Console.Write("Enter a day: ");
        string dayInput = Console.ReadLine();

        string dayLower = dayInput.ToLower();
        DayType dayType;

        if (dayLower == "friday" || dayLower == "saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }

        Console.WriteLine("It is: " + dayType);

        // REcord
        Book book1 = new Book("Atomic Habits", "James Clear", 999.50);

        // Create second object using `with` expression
        Book book2 = book1 with { title = "Deep Work", price = 799.99 };

        // Printing first book object
        Console.WriteLine("\nBook 1");
        Console.WriteLine(book1);

        // Deconstruct second object
        var (title, author, price) = book2;

        Console.WriteLine("\nBook 2 (Deconstructed)");
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Author: " + author);
        Console.WriteLine("Price: " + price);
    }
}