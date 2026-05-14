using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MarketSatisSistemi.Models;

namespace MarketSatisSistemi.Controllers
{
    public class DashboardController : Controller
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

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Əsas rəqəmlər
            ViewBag.TotalProductTypes = _context.Products.Count();
            ViewBag.TotalStock = _context.Products.Sum(p => p.Stock);
            ViewBag.TotalSalesCount = _context.Sales.Sum(s => s.Quantity);
            ViewBag.TotalRevenue = _context.Sales.Sum(s => s.TotalPrice);

            // Bütün satış tarixçəsi (Məhsul adları ilə birgə)
            var allSales = _context.Sales
                            .Include(s => s.Product)
                            .OrderByDescending(s => s.SaleDate)
                            .ToList();
            ViewBag.AllSales = allSales;

            // Qrafik üçün son 7 günün qazanc məlumatları
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Now.Date.AddDays(-i))
                .OrderBy(d => d)
                .ToList();

            var earningsData = last7Days.Select(day =>
                _context.Sales
                .Where(s => s.SaleDate.Date == day)
                .Sum(s => (decimal?)s.TotalPrice) ?? 0
            ).ToList();

            ViewBag.ChartLabels = last7Days.Select(d => d.ToString("dd.MM")).ToList();
            ViewBag.ChartData = earningsData;

            return View();
        }
    }
}