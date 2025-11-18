using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeConsoleApp.C_basics
{
    internal class C_Medium
    {
        public void Csharp_Medium() {
            Console.WriteLine("MediumCSharp: OOP, LINQ, Exception handling");

            var products = new List<Product>
            {
                new Product(1, "Shoes", 49.99m),
                new Product(2, "T-Shirt", 19.99m),
                new Product(3, "Hat", 12.50m),
                new Product(4, "Jacket", 99.00m)
            };

            // LINQ: filter and order
            var cheap = products.Where(p => p.Price < 50).OrderBy(p => p.Price).ToList();

            Console.WriteLine("Products cheaper than $50:");
            foreach (var p in cheap)
                Console.WriteLine("  " + p);

            // aggregate: sum and average
            var total = products.Sum(p => p.Price);
            var average = products.Average(p => p.Price);

            Console.WriteLine($"Total inventory value: ${total:F2}");
            Console.WriteLine($"Average price: ${average:F2}");

            // demonstrate exception handling
            try
            {
                var bad = new Product(5, "", -10); // will throw
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Caught exception creating product: {ex.Message}");
            }
        
    }
    }
}
