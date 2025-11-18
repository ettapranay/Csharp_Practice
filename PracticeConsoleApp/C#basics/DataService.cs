using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeConsoleApp.C_basics
{
    // record: immutable DTO
    public record ProductDto(int Id, string Name, decimal Price);

    public static class DataService
    {
        // Async simulated fetch that supports cancellation
        public static async Task<List<ProductDto>> FetchProductsAsync(CancellationToken ct = default)
        {
            // simulate async I/O
            await Task.Delay(500, ct);

            var list = new List<ProductDto>
        {
            new ProductDto(1, "Boots", 79.99m),
            new ProductDto(2, "Cap", 14.99m),
            new ProductDto(3, "Socks", 5.50m),
            new ProductDto(4, "Coat", 129.99m)
        };

            return list;
        }
    }

    // Generic transformer using Func<T,U> delegate
    public static class Transformer
    {
        public static IEnumerable<TResult> Transform<TSource, TResult>(IEnumerable<TSource> items, Func<TSource, TResult> projector)
        {
            foreach (var item in items)
                yield return projector(item);
        }
    }
}
