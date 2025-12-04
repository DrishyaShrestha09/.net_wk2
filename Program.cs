using System;
namespace ConsoleApp1
{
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
            // Student s1 = new Student();
            // Student s2 = new Student();


            // s1.name = "Ridan";
            // s1.age = 18;
            // s1.address = "Itahari";

            // s2.name = "Drishya";
            // s2.age = 20;
            // s2.address = "Itahari";


            // Console.WriteLine("Student 1 Details:");
            // Console.WriteLine("Name: " + s1.name);
            // Console.WriteLine("Age: " + s1.age);
            // Console.WriteLine("Address: " + s1.address);


            // Console.WriteLine("\nStudent 2 Details:");
            // Console.WriteLine("Name: " + s2.name);
            // Console.WriteLine("Age: " + s2.age);
            // Console.WriteLine("Address: " + s2.address);


            // Console.WriteLine("\nSchool Name (Static Field): " + Student.schoolName);

            // // week 4 Task 2
            // Calculators calc = new Calculators();
            // calc.PrintWelcome();

            // int resultAdd = calc.Add(5, 7);
            // Console.WriteLine("Addition Result: " + resultAdd);

            // int resultMul1 = calc.Multiply(4, 3);
            // Console.WriteLine("Multiplication Result (4 * 3): " + resultMul1);

            // int resultMul2 = calc.Multiply(10);
            // Console.WriteLine("Multiplication Result (10 * default=1): " + resultMul2);

            // ParameterDemo pd = new ParameterDemo();

            // int value = 5;
            // pd.Increase(ref value);
            // Console.WriteLine("Value after Increase: " + value);

            // pd.GetFullName(out string fullName);
            // Console.WriteLine("Full Name: " + fullName);

            // int total = pd.SumAll(2, 4, 6, 8);
            // Console.WriteLine("Sum of all numbers: " + total);

            // // Week 4 Task 4
            // // Object using default constructor
            // Player p1 = new Player();
            // Console.WriteLine("\nPlayer 1 Details:");
            // Console.WriteLine("Name: " + p1.playerName);
            // Console.WriteLine("Level: " + p1.level);
            // Console.WriteLine("Health: " + p1.health);

            // // Object using parameterized constructor
            // Player p2 = new Player("Ridan", 5, 100);
            // Console.WriteLine("\nPlayer 2 Details:");
            // Console.WriteLine("Name: " + p2.playerName);
            // Console.WriteLine("Level: " + p2.level);
            // Console.WriteLine("Health: " + p2.health);

            // // Week 4 Task 5
            // // ENUM Part
            // Console.Write("Enter a day: ");
            // string dayInput = Console.ReadLine();

            // string dayLower = dayInput.ToLower();
            // DayType dayType;

            // if (dayLower == "friday" || dayLower == "saturday")
            // {
            //     dayType = DayType.Weekend;
            // }
            // else
            // {
            //     dayType = DayType.Weekday;
            // }

            // Console.WriteLine("It is: " + dayType);

            // // REcord
            // Book book1 = new Book("Atomic Habits", "James Clear", 999.50);

            // // Create second object using `with` expression
            // Book book2 = book1 with { title = "Deep Work", price = 799.99 };

            // // Printing first book object
            // Console.WriteLine("\nBook 1");
            // Console.WriteLine(book1);

            // // Deconstruct second object
            // var (title, author, price) = book2;

            // Console.WriteLine("\nBook 2 (Deconstructed)");
            // Console.WriteLine("Title: " + title);
            // Console.WriteLine("Author: " + author);
            // Console.WriteLine("Price: " + price);

            // week 5 task 1
            // BankAccount myAcc = new BankAccount("23049382", 100000);

            // // Display account number
            // Console.WriteLine("Account Number: " + myAcc.AccountNumber);

            // // Deposit money
            // myAcc.Deposit(2000);

            // // Withdraw money
            // myAcc.Withdraw(1500);

            // // Print remaining balance
            // Console.WriteLine("Remaining Balance: " + myAcc.Balance);


            // Week 5 Task 2
            // Create Car object
            // Car car = new Car();
            // car.Brand = "Toyota Corolla";
            // car.Speed = 120;
            // car.Seats = 5;

            // // Create Motorcycle object
            // Motorcycle moto = new Motorcycle();
            // moto.Brand = "Ducati Panigale V4S";
            // moto.Speed = 80;
            // moto.HasCarrier = true;

            // // Demonstrate code reusability
            // Console.WriteLine("\n--- Car Info ---");
            // car.Start();
            // car.DisplayInfo();
            // car.Stop();

            // Console.WriteLine("\n--- Motorcycle Info ---");
            // moto.Start();
            // moto.DisplayInfo();
            // moto.Stop();

            // Week 5 Task 3
            // Nepali Teacher object
            // NepaliTeacher nep = new NepaliTeacher();
            // nep.Name = "Ridan Shrestha";
            // nep.Teaching();
            // nep.SalaryInfo();

            // Console.WriteLine();

            // // English Teacher
            // EnglishTeacher eng = new EnglishTeacher();
            // eng.Name = "Drishya Shrestha";
            // eng.Teaching(); 
            // eng.SalaryInfo();

            // Week 5 task 4
            // Printer p = new Printer();

            // // Caling overloaded methods
            // p.Print("Kaizoku ne orewa naru!");
            // p.Print(12345);
            // p.Print("Printing multiple times!", 3);

            // Week 5 Task 5 with its sub tasks
            ElectronicsStore store = new ElectronicsStore();

            // Create devices
            Laptop laptop = new Laptop("Dell", 120000);
            Smartphone phone = new Smartphone("Samsung", 55000);

            // Add devices to store
            store.AddDevice(laptop);
            store.AddDevice(phone);

            // Show all devices with details and special methods
            store.ShowAllDeviceDetails();

            // week6 task 2
            CalculateDelegate calc;

            calc = Calculate.Add;
            Console.WriteLine("Add(10, 5) = " + calc(10, 5));

            calc = Calculate.Subtract;
            Console.WriteLine("Subtract(10, 5) = " + calc(10, 5));

            Console.Write("\nEnter Original Price: ");
            double originalPrice = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\n---- Discount Calculations ----");

            Console.WriteLine("Festival Discount (20%): " +
                Calculate.CalculateFinalPrice(originalPrice, Calculate.FestivalDiscount));

            Console.WriteLine("Seasonal Discount (10%): " +
                Calculate.CalculateFinalPrice(originalPrice, Calculate.SeasonalDiscount));

            Console.WriteLine("No Discount: " +
                Calculate.CalculateFinalPrice(originalPrice, Calculate.NoDiscount));

            Console.WriteLine("Lambda Discount (30%): " +
                Calculate.CalculateFinalPrice(originalPrice, price => price * 0.7));

            // week6 task 6
            List<TourBooking> tours = new List<TourBooking>
            {
                new TourBooking { CustomerName = "Ridan", Destination = "Thailand", Price = 35000, DurationInDay = 5, IsInternational = true },
                new TourBooking { CustomerName = "Sita", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
                new TourBooking { CustomerName = "Bikash", Destination = "Singapore", Price = 55000, DurationInDay = 6, IsInternational = true },
                new TourBooking { CustomerName = "Kamal", Destination = "Chitwan", Price = 12000, DurationInDay = 4, IsInternational = false },
                new TourBooking { CustomerName = "Asha", Destination = "Dubai", Price = 48000, DurationInDay = 5, IsInternational = true }
            };

            var filtered = tours
                .Where(t => t.Price > 10000 && t.DurationInDay > 4)
                .Select(t => new
                {
                    t.CustomerName,
                    t.Destination,
                    Category = t.IsInternational ? "International" : "Domestic",
                    t.Price
                })
                .OrderBy(t => t.Category == "International")
                .ThenBy(t => t.Price);

            Console.WriteLine("=== Tour Summary Report ===\n");

            foreach (var t in filtered)
            {
                Console.WriteLine($"Customer: {t.CustomerName}");
                Console.WriteLine($"Destination: {t.Destination}");
                Console.WriteLine($"Category: {t.Category}");
                Console.WriteLine($"Price: Rs. {t.Price}");
                Console.WriteLine("-----------------------------------");
            }

        }

    }
}