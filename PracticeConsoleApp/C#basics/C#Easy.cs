using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeConsoleApp.C_basics
{
    internal class C_Easy
    {
        public void Csharp_Easy() {

            Console.WriteLine("EasyCSharp: Basics of C#");

            // basic types
            int age = 30;
            double height = 5.9;
            bool isStudent = false;
            string name = "Alex";

            Console.WriteLine($"Name: {name}, Age: {age}, Height: {height}, Student: {isStudent}");

            // array and loop
            int[] numbers = { 2, 4, 6, 8 };
            Console.Write("Numbers: ");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + (i < numbers.Length - 1 ? ", " : ""));
            }
            Console.WriteLine();

            // simple if / else
            if (age >= 18)
                Console.WriteLine("Adult");
            else
                Console.WriteLine("Minor");

            // read input
            Console.Write("Enter your favorite number: ");
            var input = Console.ReadLine();
            if (int.TryParse(input, out int fav))
            {
                Console.WriteLine($"Your favorite number is {fav} and doubled it's {fav * 2}.");
            }
            else
            {
                Console.WriteLine("That's not a valid integer.");
            }
        }
    }
}
