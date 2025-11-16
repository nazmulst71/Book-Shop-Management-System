using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Models;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _config;

    public AccountController(ApplicationDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public IActionResult AdminLogin() => View();
    public IActionResult AdminDashboard()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("AdminLogin");

        return View();
    }


    public IActionResult UserLogin() => View();

    [HttpPost]
    public IActionResult AdminLogin(string email, string password)
    {
        string adminEmail = _config["AdminCredentials:Email"];
        string adminPassword = _config["AdminCredentials:Password"];

        if (email == adminEmail && password == adminPassword)
        {
            HttpContext.Session.SetString("Email", email);
            HttpContext.Session.SetString("Name", "Admin");
            HttpContext.Session.SetString("Address", "Admin Panel");
            HttpContext.Session.SetString("Role", "Admin");

            return RedirectToAction("AdminDashboard");
        }

        ViewData["Error"] = "Invalid admin credentials.";
        return View();
    }

    [HttpPost]
    public IActionResult UserLogin(string email, string password)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        if (user != null && user.Role == "Customer")
        {
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("Name", user.Name);
            HttpContext.Session.SetString("Address", user.Address);
            HttpContext.Session.SetString("Role", user.Role);

            return RedirectToAction("Index", "Home");
        }

        ViewData["Error"] = "Invalid user credentials.";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("UserLogin");
    }


    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(string name, string email, string password, string address)
    {
        if (_context.Users.Any(u => u.Email == email))
        {
            ViewData["Error"] = "Email already registered.";
            return View();
        }

        var user = new User
        {
            Name = name,
            Email = email,
            Password = password,
            Address = address,
            Role = "Customer"
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        TempData["Message"] = "Registration successful. Please log in.";
        return RedirectToAction("UserLogin");
    }


    public IActionResult ShowUser()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("AdminLogin");

        var users = _context.Users
            .Where(u => u.Role == "Customer")
            .OrderBy(u => u.Name)
            .ToList();

        return View(users);
    }

    public IActionResult DeleteUser(int id)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("AdminLogin");

        var user = _context.Users.Find(id);
        if (user == null)
            return NotFound();

        _context.Users.Remove(user);
        _context.SaveChanges();

        TempData["Message"] = "User deleted successfully.";
        return RedirectToAction("ShowUser");
    }



}
