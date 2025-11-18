using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeConsoleApp.C_basics
{
    internal class Product
    {
        public int Id { get; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Product(int id, string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("name required", nameof(name));
            if (price < 0) throw new ArgumentOutOfRangeException(nameof(price), "price must be >= 0");

            Id = id;
            Name = name;
            Price = price;
        }

        public override string ToString() => $"{Id}: {Name} - ${Price:F2}";
    }
}
