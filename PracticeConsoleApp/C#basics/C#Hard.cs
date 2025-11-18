using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PracticeConsoleApp.C_basics
{
    public class C_Hard
    {
        // Delegate example: defines a contract for a logger callback
        public delegate void LogHandler(string message);
        public async Task Csharp_Hard() {

            Console.WriteLine("HardCSharp: Async, Generics, Delegates, Pattern matching, Reflection");

            // simple logger delegate instance
            LogHandler logger = Console.WriteLine;
            logger("Starting async fetch...");

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));

            try
            {
                var products = await DataService.FetchProductsAsync(cts.Token);
                logger($"Fetched {products.Count} products.");

                // use generic transformer to project to anonymous summary with pattern matching
                var summaries = Transformer.Transform(products, p => new { p.Id, p.Name, p.Price });

                Console.WriteLine("Products summary (pattern matching to show cheap/expensive):");
                foreach (var s in summaries)
                {
                    // pattern matching on price with relational patterns
                    string category = s.Price switch
                    {
                        < 10 => "Very Cheap",
                        >= 10 and < 50 => "Cheap",
                        >= 50 and < 100 => "Moderate",
                        _ => "Expensive"
                    };
                    Console.WriteLine($"  {s.Id}: {s.Name} - ${s.Price:F2} => {category}");
                }

                // LINQ to compute top expensive
                var top = products.OrderByDescending(p => p.Price).First();
                Console.WriteLine($"Most expensive: {top.Name} at ${top.Price:F2}");

                // Reflection: inspect ProductDto type metadata
                Console.WriteLine("Reflection: ProductDto properties:");
                var props = typeof(ProductDto).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                foreach (var prop in props)
                    Console.WriteLine($"  {prop.Name} : {prop.PropertyType.Name}");
            }
            catch (OperationCanceledException)
            {
                logger("Operation was canceled.");
            }

            // Demonstrate a generic method with constraint and exception-safe behavior
            int ComputeFactorial(int n)
            {
                if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
                int result = 1;
                for (int i = 2; i <= n; i++) result *= i;
                return result;
            }

            Console.WriteLine($"Factorial of 6 is {ComputeFactorial(6)}"); // 720

        }
    }
}
