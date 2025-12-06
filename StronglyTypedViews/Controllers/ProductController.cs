using Microsoft.AspNetCore.Mvc;
using StronglyTypedViews.Models;

namespace StronglyTypedViews.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99M, Quantity = 5 },
            new Product { Id = 2, Name = "Mouse", Price = 25.50M, Quantity = 20 },
            new Product { Id = 3, Name = "Keyboard", Price = 75.00M, Quantity = 15 }
        };

       // Display list of products
        public ActionResult Index()
        {
            return View(products);
        }

        // Display single product details
        public ActionResult Details(int id)
        {
            Product product = products.Find(p => p.Id == id);
            return View(product);
        }
    }
}
