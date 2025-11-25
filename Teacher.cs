using System;

namespace ConsoleApp1
{
    public class Teacher
    {
        public string Name { get; set; }

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // This method cannot be overridden because it's NOT virtual
        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}'s salary is processed monthly.");
        }
    }
}
