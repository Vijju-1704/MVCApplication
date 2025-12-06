using Microsoft.AspNetCore.Mvc;
using PartialViewsDemo.Models;

namespace PartialViewDemo.ViewComponents
{
    public class ProductsViewComponent : ViewComponent
    {
        private static readonly List<Product> products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99M, Category = "Electronics", InStock = true },
            new Product { Id = 2, Name = "Phone", Price = 599.99M, Category = "Electronics", InStock = true },
            new Product { Id = 3, Name = "Desk", Price = 299.99M, Category = "Furniture", InStock = false }
        };

        public IViewComponentResult Invoke()
        {
            // Use the shared partial view
            return View("~/Views/Shared/_ProductList.cshtml", products);
        }
    }
}