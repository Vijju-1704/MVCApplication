using Microsoft.AspNetCore.Mvc;

namespace LayoutPracticeApp.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            ViewData["ProductId"] = id;
            return View();
        }
    }
}
