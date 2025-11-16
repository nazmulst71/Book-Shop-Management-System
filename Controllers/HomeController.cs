using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Models;

namespace OnlineBookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string searchTerm)
        {
            var booksQuery = _context.Books.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                booksQuery = booksQuery
                    .Where(b => b.Title.ToLower().Contains(searchTerm.ToLower()));
            }

            var books = booksQuery
                .OrderByDescending(b => b.Quantity > 0) // In-stock books first
                .ThenByDescending(b => b.Id)            // Then newest first
                .ToList();

            return View(books);
        }



        /*  public IActionResult Index()
          {
              var books = _context.Books.ToList();
              if (books == null) books = new List<Book>();
              return View(books);
          }*/
    }
}
