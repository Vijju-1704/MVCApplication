using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCApplication.Data;
using MVCApplication.ViewModels;
using System;

namespace MVCApplication.Controllers
{
    public class BookController : Controller
    {
        private readonly AppDbContext _context;

        public BookController(AppDbContext context)
        {
            _context = context;
        }

        // LIST - Using ViewModel to display simplified data
        public IActionResult Index()
        {
            var books = _context.Books
                .Include(b => b.Category)
                .Select(b => new BookDisplayViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    FormattedPrice = "$" + b.Price.ToString("F2"),
                    CategoryName = b.Category.Name,
                    YearsOld = DateTime.Now.Year - b.PublishedDate.Year
                })
                .ToList();

            return View(books);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            var viewModel = new BookFormViewModel
            {
                PublishedDate = DateTime.Today,
                Categories = GetCategories()
            };

            return View(viewModel);
        }

        // CREATE - POST
        [HttpPost]
        public IActionResult Create(BookFormViewModel viewModel)
        {
            ModelState.Remove("Categories");
            if (ModelState.IsValid)
            {
                // Convert ViewModel to Model
                var book = new Book
                {
                    Title = viewModel.Title,
                    Author = viewModel.Author,
                    Price = viewModel.Price,
                    CategoryId = viewModel.CategoryId,
                    PublishedDate = viewModel.PublishedDate
                };

                _context.Books.Add(book);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            // Reload categories if validation fails
            viewModel.Categories = GetCategories();
            return View(viewModel);
        }

        private List<Category> GetCategories()
        {
            return _context.Categories
                    .ToList();
        }
    }
}
