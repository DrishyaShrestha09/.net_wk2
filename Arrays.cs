// // Task 4
// namespace ConsoleApp1
// {
//     class Arrays
//     {
//         static void Main(string[] args)
//         {

//             int[] numbers = [10, 20, 30, 40, 50];


//             //  ascending order
//             Array.Sort(numbers);
//             Console.WriteLine("\nascending order:");
//             for (int i = 0; i < numbers.Length; i++)
//             {
//                 Console.WriteLine(numbers[i]);
//             }

//             //  reversing sorted array
//             Array.Reverse(numbers);
//             Console.WriteLine("\ndescending order:");
//             for (int i = 0; i < numbers.Length; i++)
//             {
//                 Console.WriteLine(numbers[i]);
//             }

//             // searching the position of number
//             int searchNumber = 30;
//             int position = Array.IndexOf(numbers, searchNumber);

//             if (position != -1)
//             {
//                 Console.WriteLine($"\nThe number {searchNumber} is found at index {position}.");
//             }
//             else
//             {
//                 Console.WriteLine($"\nThe number {searchNumber} is not found in the array.");
//             }
//         }
//     }
// }