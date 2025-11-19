using System;
namespace consoleapp1
{
    class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter obtained marks: ");
        string marksInput = Console.ReadLine();
        Console.Write("Enter total marks: ");
        string totalInput = Console.ReadLine();

        // Using TryParse
        int marks = 0;
        int total = 0;

        int.TryParse(marksInput, out marks);
        int.TryParse(totalInput, out total);

        // BREAKPOINT 1: Before calculation it checks the values of marks and total

        double percentage = marks / total * 100;  // here marks and total are int so while performing integer division, decimal part will be truncated to solve this we need to cast one of them to double.

        // BREAKPOINT 2: After calculation it checks the value of percentage
        Console.WriteLine("Percentage: " + percentage);

        


        Console.Write("Enter obtained marks: ");
        string marksInput = Console.ReadLine();
        Console.Write("Enter total marks: ");
        string totalInput = Console.ReadLine();

        // Using TryParse
        int marks = 0;
        int total = 0;

        if (!int.TryParse(marksInput, out marks) || !int.TryParse(totalInput, out total))
        {
            Console.WriteLine("Invalid input! Please enter integers.");
            return;
        }

         // BREAKPOINT 1: Before calculation it checks the values of marks and total
        double percentage = ((double)marks / total) * 100;  // corrected version

        // BREAKPOINT 2: After calculation it checks the value of percentage
        Console.WriteLine("Percentage: " + percentage + "%");
    }
}

}



