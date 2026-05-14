using Microsoft.AspNetCore.Mvc;
using MarketSatisSistemi.Models;

namespace MarketSatisSistemi.Controllers
{
    public class ProductController : Controller
    {
        // TƏHLÜKƏSİZLİK DİVARI: Yalnız Admin girə bilər
        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            var role = HttpContext.Request.Cookies["UserRole"];
            if (role != "Admin")
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
            base.OnActionExecuting(context);
        }

        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!_context.Products.Any())
            {
                _context.Products.Add(new Product { Name = "Çörək", Price = 0.70m, Stock = 50, ExpirationDate = DateTime.Now.AddDays(3) });
                _context.Products.Add(new Product { Name = "Süd", Price = 2.50m, Stock = 20, ExpirationDate = DateTime.Now.AddDays(7) });
                _context.Products.Add(new Product { Name = "Pendir", Price = 4.00m, Stock = 15, ExpirationDate = DateTime.Now.AddMonths(1) });
                _context.SaveChanges();
            }
            return View(_context.Products.ToList());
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
                return RedirectToAction("Index");
            }
            return View(product);
        }

        // --- YENİ: REDAKTƏ ETMƏK ---
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        // --- YENİ: SİLMƏK ---
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // --- YENİ: SÜRƏTLİ STOK ARTIRMAQ ---
        [HttpPost]
        public IActionResult AddStock(int id, int addedAmount)
        {
            var product = _context.Products.Find(id);
            if (product != null && addedAmount > 0)
            {
                product.Stock += addedAmount;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}