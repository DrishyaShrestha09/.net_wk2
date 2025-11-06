// Task 5
namespace ConsoleApp1
{
    public class Dates
    {
        static void Main(string[] args)
        {

            DateTime birthDate = new DateTime(2005, 9, 18);
            DateTime currentDate = DateTime.Now;
            TimeSpan ageSpan = currentDate - birthDate;
            int ageInYears = (int)(ageSpan.Days / 365.25);

            Console.WriteLine("Birthdate: " + birthDate.ToShortDateString());
            Console.WriteLine("Current Date: " + currentDate.ToShortDateString());
            Console.WriteLine("Age in years: " + ageInYears);

            DateTime newDate = birthDate.AddDays(10);
            Console.WriteLine("Birthdate + 10 days: " + newDate.ToShortDateString());
        }
    }
}