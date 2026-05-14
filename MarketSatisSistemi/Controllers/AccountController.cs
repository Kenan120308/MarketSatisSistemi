using Microsoft.AspNetCore.Mvc;
using MarketSatisSistemi.Models; // Bu sətir mütləq olmalıdır
using System.Linq;

namespace MarketSatisSistemi.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            if (!_context.Users.Any())
            {
                _context.Users.Add(new User { Username = "admin", Password = "123", Role = "Admin" });
                _context.Users.Add(new User { Username = "satici", Password = "123", Role = "Satici" });
                _context.SaveChanges();
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                HttpContext.Response.Cookies.Append("UserRole", user.Role);
                HttpContext.Response.Cookies.Append("Username", user.Username);

                if (user.Role == "Admin") return RedirectToAction("Index", "Dashboard");
                else return RedirectToAction("Index", "Sale");
            }

            ViewBag.Error = "İstifadəçi adı və ya şifrə səhvdir!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Response.Cookies.Delete("UserRole");
            HttpContext.Response.Cookies.Delete("Username");
            return RedirectToAction("Login");
        }
    }
}