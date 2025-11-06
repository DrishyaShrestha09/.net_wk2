// Task 6
namespace ConsoleApp1
{
    class FruitListExample
    {
        static void Main(string[] args)
        {

            List<string> fruits = ["Mango", "Lychee", "Banana", "Grapes"];

            fruits.Remove("Banana");

            Console.WriteLine("Fruits in the list:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
            {
                { 1, "Mango" },
                { 2, "Apple" },
                { 3, "Orange" },
                { 4, "Strawberry" }
            };

            Console.WriteLine("\nFruit Dictionary:");
            Console.WriteLine("ID - Name");
            foreach (KeyValuePair<int, string> entry in fruitDictionary)
            {
                Console.WriteLine($"ID: {entry.Key}, Fruit: {entry.Value}");
            }
        }
    }
}
