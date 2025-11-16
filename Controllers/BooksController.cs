using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Models;

namespace OnlineBookStore.Controllers
{
    public class BooksController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment environment;

        public BooksController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            this._context = context;
            this.environment = environment;
        }

        public IActionResult Index()
        {
            // var books = _context.Books.ToList(); // or new List<Book>() if no books

            var books = new List<Book>();
        

            return View(books);
        }



        public IActionResult showbook()
        {
            var books = _context.Books.OrderByDescending(b => b.Id).ToList();
            if (books == null) books = new List<Book>();
            return View(books);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public IActionResult Create(BookDto bookdto)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Account");


            if (bookdto.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "The image file is required");
            }

            if (!ModelState.IsValid)
            {
                return View(bookdto);
            }

            //save the image file
            string newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            newFileName += Path.GetExtension(bookdto.ImageFile!.FileName);

            string imageFullpath = environment.WebRootPath + "/books/" + newFileName;
            using (var stream = System.IO.File.Create(imageFullpath))
            {
                bookdto.ImageFile.CopyTo(stream);
            }


            //save the new book in the data abse

            Book book = new Book()
            {
                Title = bookdto.Title,
                AuthorName = bookdto.AuthorName,
                Description = bookdto.Description,
                Price       = bookdto.Price,
                Category = bookdto.Category,
                ImageFileName = newFileName,
                CreatedAt = DateTime.Now,
                Quantity = bookdto.Quantity

            };

            _context.Books.Add(book);
            _context.SaveChanges();

            return RedirectToAction("showbook", "Books");
        }


        public IActionResult Edit(int Id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("AdminLogin", "Account");


            var book = _context.Books.Find(Id);

            if(book == null)
            {
                return RedirectToAction("showbook", "Books");
            }

            var bookdto= new BookDto()
            {
                Title = book.Title,
                AuthorName = book.AuthorName,
                Description = book.Description,
                Price = book.Price,
                Category = book.Category,
                Quantity = book.Quantity    

            };

            ViewData["Id"] = book.Id;
            ViewData["ImageFileName"] = book.ImageFileName;
            ViewData["createdAt"] = book.CreatedAt.ToString("MM/dd/yyyy");

            return View(bookdto);

        }

        [HttpPost]
        public IActionResult Edit(int Id, BookDto bookdto)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("AdminLogin", "Account");


            var book = _context.Books.Find(Id);

            if(book == null)
            {
                return RedirectToAction("showbook", "Books");
            }


            if (!ModelState.IsValid)
            {
                ViewData["Id"] = book.Id;
                ViewData["ImageFileName"] = book.ImageFileName;
                ViewData["createdAt"] = book.CreatedAt.ToString("MM/dd/yyyy");
                return View(bookdto);
            }

            string newFileName = book.ImageFileName;
            if(bookdto.ImageFile != null)
            {
                newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                newFileName += Path.GetExtension(bookdto.ImageFile.FileName);
                string imageFullpath = environment.WebRootPath + "/books/" + newFileName;
                using (var stream = System.IO.File.Create(imageFullpath))
                {
                    bookdto.ImageFile.CopyTo(stream);
                }

                //delete old image

                string oldImageFullPath = environment.WebRootPath + "/books/" + book.ImageFileName;
                System.IO.File.Delete(oldImageFullPath);
            }

            //update the product in database

            book.Title = bookdto.Title;
            book.AuthorName = bookdto.AuthorName;
            book.Description = bookdto.Description;
            book.Category = bookdto.Category;
            book.Price = bookdto.Price;
            book.ImageFileName = newFileName;
            book.Quantity = book.Quantity;

            _context.SaveChanges();
            return RedirectToAction("showbook", "Books");

          
        }



        //Delete Action
        public IActionResult Delete(int Id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("AdminLogin", "Account");

            var book = _context.Books.Find(Id);
            if (book == null)
            {
                return RedirectToAction("showbook", "Books");
            }
            string imageFullpath = environment.WebRootPath + "/books/" + book.ImageFileName;
            System.IO.File.Delete(imageFullpath);

            _context.Books.Remove(book);
            _context.SaveChanges(true);

            return RedirectToAction("showbook", "Books");
        }  
    }
}