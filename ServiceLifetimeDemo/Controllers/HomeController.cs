using Microsoft.AspNetCore.Mvc;
using ServiceLifetimeDemo.Data;
using ServiceLifetimeDemo.Models;
using ServiceLifetimeDemo.Services;

namespace ServiceLifetimeDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITransientService _transientService1;
        private readonly ITransientService _transientService2;
        private readonly IScopedService _scopedService1;
        private readonly IScopedService _scopedService2;
        private readonly ISingletonService _singletonService1;
        private readonly ISingletonService _singletonService2;
        private readonly OperationService _operationService;
        private readonly AppDbContext _context;

        public HomeController(
            ITransientService transientService1,
            ITransientService transientService2,
            IScopedService scopedService1,
            IScopedService scopedService2,
            ISingletonService singletonService1,
            ISingletonService singletonService2,
            OperationService operationService,
            AppDbContext context)
        {
            _transientService1 = transientService1;
            _transientService2 = transientService2;
            _scopedService1 = scopedService1;
            _scopedService2 = scopedService2;
            _singletonService1 = singletonService1;
            _singletonService2 = singletonService2;
            _operationService = operationService;
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Transient1 = _transientService1.OperationId;
            ViewBag.Transient2 = _transientService2.OperationId;
            ViewBag.Scoped1 = _scopedService1.OperationId;
            ViewBag.Scoped2 = _scopedService2.OperationId;
            ViewBag.Singleton1 = _singletonService1.OperationId;
            ViewBag.Singleton2 = _singletonService2.OperationId;

            ViewBag.OperationTransient = _operationService.TransientService.OperationId;
            ViewBag.OperationScoped = _operationService.ScopedService.OperationId;
            ViewBag.OperationSingleton = _operationService.SingletonService.OperationId;

            return View();
        }

        public IActionResult Products()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction("Products");
            }
            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                _context.SaveChanges();
                return RedirectToAction("Products");
            }
            return View(product);
        }

        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("Products");
        }
    }
}