using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1
{
    class Book
    {
        public string Title { get; set; }
        public double Price { get; set; }
    }

    class Student
    {
        public string Name { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 1. Selecting / Projection 
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squaredNumbers = numbers.Select(n => n * n);

            Console.WriteLine("Squared Numbers:");
            foreach (var s in squaredNumbers)
                Console.WriteLine(s);


            // 2. Filtering
            List<Book> books = new List<Book>
            {
                new Book { Title = "C# Programming", Price = 1500 },
                new Book { Title = "Data Science Guide", Price = 2200 },
                new Book { Title = "Novel - Life Story", Price = 800 },
                new Book { Title = "Artificial Intelligence", Price = 1800 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("\nPremium Books (Price > Rs.1000):");
            foreach (var b in premiumBooks)
                Console.WriteLine($"{b.Title} - Rs.{b.Price}");


            // 3. Sorting (OrderBy)
            List<Student> students = new List<Student>
            {
                new Student { Name = "Ridan" },
                new Student { Name = "Aarav" },
                new Student { Name = "Sarita" },
                new Student { Name = "Bibek" },
                new Student { Name = "Niraj" },
                new Student { Name = "Kamal" },
                new Student { Name = "Dipesh" },
                new Student { Name = "Sita" },
                new Student { Name = "Alisha" },
                new Student { Name = "Rojina" }
            };

            var sortedStudents = students.OrderBy(s => s.Name);

            Console.WriteLine("\nAAA Scholarship Students (Sorted Alphabetically):");
            foreach (var s in sortedStudents)
                Console.WriteLine(s.Name);

            // 4. AGGREGATION 
            List<CashierSales> cashiers = new List<CashierSales>
            {
                new CashierSales { Name = "Asha", Sales = 5000 },
                new CashierSales { Name = "Bikash", Sales = 7200 },
                new CashierSales { Name = "Sita", Sales = 4300 },
                new CashierSales { Name = "Rohan", Sales = 8100 }
            };

            int totalCashiers = cashiers.Count();
            double totalSales = cashiers.Sum(c => c.Sales);
            double highestSales = cashiers.Max(c => c.Sales);
            double lowestSales = cashiers.Min(c => c.Sales);
            double avgSales = cashiers.Average(c => c.Sales);

            Console.WriteLine("Total Cashiers: " + totalCashiers);
            Console.WriteLine("Total Sales: " + totalSales);
            Console.WriteLine("Highest Sales: " + highestSales);
            Console.WriteLine("Lowest Sales: " + lowestSales);
            Console.WriteLine("Average Sales: " + avgSales);


            // 5.  QUANTIFIER 
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { FullName = "Ramesh", Age = 20 },
                new Applicant { FullName = "Sarina", Age = 19 },
                new Applicant { FullName = "Kamal", Age = 22 },
                new Applicant { FullName = "Bishal", Age = 17 }
            };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("\nAny applicant under 18: " + anyUnder18);
            Console.WriteLine("All applicants above 16: " + allAbove16);


            //6. ELEMENT OPERATORS 
            List<Music> songs = new List<Music>
            {
                new Music { Title = "Song A", Duration = 180 },
                new Music { Title = "Song B", Duration = 250 },
                new Music { Title = "Song C", Duration = 130 },
                new Music { Title = "Song D", Duration = 300 }
            };

            var firstSong = songs.First();
            var lastSong = songs.Last();
            var firstAbove4Min = songs.First(s => s.Duration > 240);
            var safeFirstAbove10Min = songs.FirstOrDefault(s => s.Duration > 600);

            Console.WriteLine("\nFirst Song: " + firstSong.Title);
            Console.WriteLine("Last Song: " + lastSong.Title);
            Console.WriteLine("First Song Above 4 Minutes: " + firstAbove4Min.Title);
            Console.WriteLine("First Song Above 10 Minutes: " +
                (safeFirstAbove10Min != null ? safeFirstAbove10Min.Title : "None"));
        }
    }
}
