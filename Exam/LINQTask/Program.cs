using LINQTask;
using System.Xml.Linq;

namespace LINQTask
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 1500, Category = "Electronics", Stock = 10 },
                new Product { Id = 2, Name = "Smartphone", Price = 800, Category = "Electronics", Stock = 20 },
                new Product { Id = 3, Name = "Table", Price = 200, Category = "Furniture", Stock = 5 },
                new Product { Id = 4, Name = "Headphones", Price = 300, Category = "Electronics", Stock = 15 },
                new Product { Id = 5, Name = "Chair", Price = 100, Category = "Furniture", Stock = 8 }
            };

            //1.Get products with price > 1000.
            var expensiveProducts = products.Where(p => p.Price > 1000);
            Console.WriteLine("\nExpensive Products:");
            foreach (var product in expensiveProducts)
            {
                Console.WriteLine(product);
            }

            //2. Sort products by price descending.
            var sortedProducts = products.OrderByDescending(p => p.Price);
            Console.WriteLine("\nSorted Products:");
            foreach (var product in sortedProducts)
            {
                Console.WriteLine(product);
            }

            //3. Return first Electronics product.
            var firstElectronicsProduct = products.FirstOrDefault(p => p.Category == "Electronics");
            Console.WriteLine("\nFirst Electronics Product:");
            if (firstElectronicsProduct != null)
            {
                Console.WriteLine(firstElectronicsProduct);
            }
            else
            {
                Console.WriteLine("No Electronics product found.");
            }

            //4. Group products by category.
            var groupedProducts = products.GroupBy(p => p.Category);
            Console.WriteLine("\nGrouped Products:");
            Console.WriteLine();
            foreach (var product in groupedProducts)
            {
                Console.WriteLine($"Category: {product.Key}");
                foreach(var item in product)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine();
            }

            //5. Select only Name and Price using projection.
            var nameAndPrice = products.Select(p => new { p.Name, p.Price });
            Console.WriteLine("\nName and Price:");
            foreach (var item in nameAndPrice)
            {
                Console.WriteLine($"Name: {item.Name} Price: {item.Price}");
            }
        }
    }
}