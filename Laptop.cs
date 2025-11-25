using System;

namespace ConsoleApp1
{
    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price)
            : base(brand, price)
        {
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop Brand: {Brand}");
            Console.WriteLine($"Laptop Price: Rs. {Price}");
        }

        public void TurnOnBattery()
        {
            Console.WriteLine("Laptop battery is now ON.");
        }
    }
}
