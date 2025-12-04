using System;

namespace ConsoleApp1
{
    public delegate int CalculateDelegate(int a, int b);
    public delegate double DiscountStrategy(double price);

    public class Calculate
    {
        public static int Add(int x, int y)
        {
            return x + y;
        }

        public static int Subtract(int x, int y)
        {
            return x - y;
        }

        public static double FestivalDiscount(double price)
        {
            return price * 0.8;
        }

        public static double SeasonalDiscount(double price)
        {
            return price * 0.9;
        }

        public static double NoDiscount(double price)
        {
            return price;
        }

        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            return strategy(originalPrice);
        }
    }
}
