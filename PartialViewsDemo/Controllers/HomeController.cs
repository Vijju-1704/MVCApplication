using Microsoft.AspNetCore.Mvc;
using PartialViewsDemo.Models;
using System.Diagnostics;

namespace PartialViewsDemo.Controllers
{
    public class HomeController : Controller
    {
        // Sample data
        private static readonly List<Product> products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99M, Category = "Electronics", InStock = true },
            new Product { Id = 2, Name = "Phone", Price = 599.99M, Category = "Electronics", InStock = true },
            new Product { Id = 3, Name = "Desk", Price = 299.99M, Category = "Furniture", InStock = false },
            new Product { Id = 4, Name = "Monitor", Price = 399.99M, Category = "Electronics", InStock = true }
        };

        private static readonly List<Customer> customers = new()
        {
            new Customer { Id = 1, Name = "John Doe", Email = "john@example.com", Phone = "123-456-7890" },
            new Customer { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Phone = "098-765-4321" },
            new Customer { Id = 3, Name = "Bob Johnson", Email = "bob@example.com", Phone = "555-123-4567" }
        };

        // Main dashboard page
        public IActionResult Index()
        {
            var dashboard = new Dashboard
            {
                Products = products,
                Customers = customers,
                TotalOrders = 150,
                TotalRevenue = 45000.00M
            };
            return View(dashboard);
        }

        // Returns partial view for products only
        public IActionResult GetProducts()
        {
            return PartialView("_ProductList", products);
        }

        // Returns partial view for customers only
        public IActionResult GetCustomers()
        {
            return PartialView("_CustomerList", customers);
        }

        // AJAX call to load product details
        public IActionResult ProductDetails(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return PartialView("_ProductDetails", product);
        }
    }
}
