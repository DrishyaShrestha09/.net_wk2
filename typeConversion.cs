// Task 3
namespace ConsoleApp1
{
    class TypeConversion
    {
        static void Main(string[] args)
        {
            byte a = 10;
            short b = 20;
            int c = 30;
            long d = 40000000L;
            float e = 5.5f;
            double f = 19.99;
            decimal g = 99.99m;
            char h = 'X';
            bool i = true;

            int value = 42;
            int conversion = Convert.ToInt32(value);

            string number = "3.14";
            double doubleconvert = Convert.ToDouble(number);

            Console.WriteLine("byte: " + a);
            Console.WriteLine("short: " + b);
            Console.WriteLine("int: " + c);
            Console.WriteLine("long: " + d);
            Console.WriteLine("float: " + e);
            Console.WriteLine("double: " + f);
            Console.WriteLine("decimal: " + g);
            Console.WriteLine("char: " + h);
            Console.WriteLine("bool: " + i);

            Console.WriteLine($"The converted value is: {conversion}");
            Console.WriteLine($"The value of doubleconvert is: {doubleconvert}");
        }
    }
}