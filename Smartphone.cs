using System;

namespace ConsoleApp1
{
    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price)
            : base(brand, price)
        {
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone Brand: {Brand}");
            Console.WriteLine($"Smartphone Price: Rs. {Price}");
        }

        public void EnableCamera()
        {
            Console.WriteLine("Smartphone camera is now ENABLED.");
        }
    }
}
