using Azure;
using ECommerceManagementSystem.Data;
using ECommerceManagementSystem.DTOs;
using ECommerceManagementSystem.Enums;
using ECommerceManagementSystem.Implementations;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exam
{
    public class Program
    {
        static async Task Main(string[] args)
        {

            using (AppDbContext context = new AppDbContext())
            {
                //var categories = new List<Category>
                //{
                //    new Category { Name = "Electronics" },
                //    new Category { Name = "Books" },
                //    new Category { Name = "Clothing" }
                //};

                //var products = new List<Product>
                //{
                //    new Product
                //    {
                //        Name = "Laptop",
                //        Price = 25000m,
                //        Category = categories[0]
                //    },
                //    new Product
                //    {
                //        Name = "Clean Code",
                //        Price = 500m,
                //        Category = categories[1]
                //    },
                //    new Product
                //    {
                //        Name = "T-Shirt",
                //        Price = 200m,
                //        Category = categories[2]
                //    }
                //};


                //var users = new List<User>
                //{
                //    new User
                //    {
                //        Name = "Ahmed",
                //        Email = "ahmed@example.com",
                //        Password = "123456"
                //    },
                //    new User
                //    {
                //        Name = "Sara",
                //        Email = "sara@example.com",
                //        Password = "123456"
                //    },
                //    new User
                //    {
                //        Name = "Omar",
                //        Email = "omar@example.com",
                //        Password = "123456"
                //    }
                //};


                //var orders = new List<Order>
                //{
                //    new Order
                //    {
                //        OrderDate = DateTime.Now.AddDays(-2),
                //        Status = OrderStatus.Pending,
                //        User = users[0]
                //    },
                //    new Order
                //    {
                //        OrderDate = DateTime.Now.AddDays(-1),
                //        Status = OrderStatus.Delivered,
                //        User = users[1]
                //    },
                //    new Order
                //    {
                //        OrderDate = DateTime.Now,
                //        Status = OrderStatus.Shipped,
                //        User = users[2]
                //    }
                //};


                //var orderItems = new List<OrderItem>
                //{
                //    new OrderItem
                //    {
                //        Quantity = 1,
                //        Order = orders[0],
                //        Product = products[0]
                //    },
                //    new OrderItem
                //    {
                //        Quantity = 2,
                //        Order = orders[1],
                //        Product = products[1]
                //    },
                //    new OrderItem
                //    {
                //        Quantity = 3,
                //        Order = orders[2],
                //        Product = products[2]
                //    }
                //};


                //var payments = new List<Payment>
                //{
                //    new Payment
                //    {
                //        Status = PaymentStatus.Pending,
                //        Amount = 25000m,
                //        PaymentDate = DateTime.Now.AddDays(-2),
                //        Order = orders[0],
                //    },
                //    new Payment
                //    {
                //        Status = PaymentStatus.Completed,
                //        Amount = 1000m,
                //        PaymentDate = DateTime.Now.AddDays(-1),
                //        Order = orders[1],
                //    },
                //    new Payment
                //    {
                //        Status = PaymentStatus.Completed,
                //        Amount = 600m,
                //        PaymentDate = DateTime.Now,
                //        Order = orders[2],
                //    }
                //};

                //context.AddRange(categories);
                //context.AddRange(products);
                //context.AddRange(users);
                //context.AddRange(orders);
                //context.AddRange(orderItems);
                //context.AddRange(payments);

                //context.SaveChanges();



                //var productsWithCategories = context.Products
                //    .Include(p => p.Category)
                //    .ToList();

                //Console.WriteLine("\n1.Get all products with category names");
                //foreach (var product in productsWithCategories)
                //{
                //    Console.WriteLine($"Product: {product.Name}, Category: {product.Category.Name}");
                //}

                //var lowStockProducts = context.Products
                //    .Where(p => p.Stock < 10)
                //    .ToList();
                //Console.WriteLine("\n2.Get low stock products.");

                //foreach (var product in lowStockProducts)
                //{
                //    Console.WriteLine($"Low Stock Product: {product.Name}, Stock: {product.Stock}");
                //}


                //var topExpensiveProducts = context.Products.OrderByDescending(p => p.Price)
                //    .Take(5)
                //    .ToList();
                //Console.WriteLine("\n3.Get top 5 expensive products.");
                //foreach (var product in topExpensiveProducts)
                //{
                //    Console.WriteLine($"Expensive Product: {product.Name}, Price: {product.Price}");
                //}


                //var ordersWithDetails = context.Orders
                //    .Include(o => o.User)
                //    .Include(o => o.Products)
                //    .Include(o => o.Payment)
                //    .ToList();

                //Console.WriteLine("\n4.Get all orders with user/ payment / products.");

                //foreach (var order in ordersWithDetails) 
                //{
                //    Console.WriteLine($"Order ID: {order.Id}, User: {order.User.Name}, Payment Status: {order.Payment.Status}");
                //    foreach (var product in order.Products)
                //    {
                //        Console.WriteLine($" - Product: {product.Name}");
                //    }
                //}


                //var totalSalesAmount = context.Payments
                //    .Where(p => p.Status == PaymentStatus.Completed)
                //    .Sum(p => p.Amount);
                //Console.WriteLine("\n5.Get total sales amount.");
                //Console.WriteLine(totalSalesAmount);


                //var ordersCountByUser = context.Orders
                //    .GroupBy(o => o.UserId)
                //    .Select(g => new { UserId = g.Key, OrdersCount = g.Count() })
                //    .ToList();
                //Console.WriteLine("\n6.Get orders count for each user.");
                //foreach (var order in ordersCountByUser) 
                //{
                //    Console.WriteLine($"User ID: {order.UserId}, Orders Count: {order.OrdersCount}");
                //}


                //var mostSoldProducts = context.OrderItems
                //    .GroupBy(oi => oi.ProductId)
                //    .Select(g => new { ProductId = g.Key, TotalQuantity = g.Sum(oi => oi.Quantity) })
                //    .OrderByDescending(g => g.TotalQuantity)
                //    .Take(5)
                //    .ToList();

                //Console.WriteLine("\n7.Get most sold products.");
                //foreach (var product in mostSoldProducts)
                //{
                //    Console.WriteLine($"Product ID: {product.ProductId}, Total Quantity Sold: {product.TotalQuantity}");
                //}

                //string searchTerm = "Laptop";
                //var searchResults = context.Products
                //    .Where(p => p.Name.Contains(searchTerm))
                //    .ToList();

                //Console.WriteLine("\n8.Search products by name.");
                //foreach (var product in searchResults)
                //{
                //    Console.WriteLine($"{product}");
                //}

                //var searchResultsCount = context.Products
                //    .Where(p => p.CreatedAt.Month == DateTime.Now.Month && p.CreatedAt.Year == DateTime.Now.Year)
                //    .ToList();
                //Console.WriteLine("\n9.Get orders created this month.");
                //foreach (var product in searchResultsCount)
                //{
                //    Console.WriteLine($"{product}");
                //}

                //var categoriesByProductCount = context.Categories
                //    .Select(c => new { Category = c, ProductCount = c.Products.Count })
                //    .OrderByDescending(c => c.ProductCount)
                //    .ToList();
                //Console.WriteLine("\n10.Get categories ordered by number of products.");
                //foreach (var category in categoriesByProductCount)
                //{
                //    Console.WriteLine($"Category: {category.Category.Name}, Product Count: {category.ProductCount}");
                //}

            }


            var productRepo = new ProductRepository(new AppDbContext());

            //DTO
            var productDTOs = await productRepo.FilterBy(p => p.Price > 1000)
                .Select(p => new ProductDto
                {
                    Name = p.Name,
                    Price = p.Price
                })
                .ToListAsync();
            Console.WriteLine("\nDto");
            foreach (var product in productDTOs)
            {
                Console.WriteLine($"Product Name: {product.Name}, Price: {product.Price}");
            }



            var products = await productRepo.GetAllAsync();

            Console.WriteLine("\nGet all products using repository pattern.");
            foreach (var product in products)
            {
                Console.WriteLine(product);
            }


            var productPaginated = await productRepo.GetWithPaginate(1, 2);
            Console.WriteLine("\nProduct pagination (Page 1, Size 2):");
            foreach (var product in productPaginated)
            {
                Console.WriteLine(product);
            }


            var filteredProducts = productRepo.FilterBy(p => p.Price > 1000);
            Console.WriteLine("\nFiltered products (Price > 1000):");
            foreach (var product in filteredProducts)
            {
                Console.WriteLine(product);
            }

        }
    }
  
}