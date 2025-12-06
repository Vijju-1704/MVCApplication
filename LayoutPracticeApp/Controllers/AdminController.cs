using Microsoft.AspNetCore.Mvc;

namespace LayoutPracticeApp.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Settings()
        {
            return View();
        }
    }
}
