using Microsoft.AspNetCore.Mvc;
using MarketSatisSistemi.Models;

namespace MarketSatisSistemi.Controllers
{
    public class SaleController : Controller
    {
        // TƏHLÜKƏSİZLİK DİVARI: Qeydiyyatsız şəxslər girə bilməz
        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            var role = HttpContext.Request.Cookies["UserRole"];
            if (string.IsNullOrEmpty(role)) // Əgər rol boşdursa (yəni giriş etməyibsə)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
            base.OnActionExecuting(context);
        }

        private readonly AppDbContext _context;

        public SaleController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Products = _context.Products.Where(p => p.Stock > 0).ToList();
            return View();
        }

        // BURA DƏYİŞDİ: Artıq bir yox, çoxlu məhsul (siyahı) qəbul edir
        [HttpPost]
        public IActionResult ProcessSale(int[] productIds, int[] quantities)
        {
            if (productIds == null || productIds.Length == 0)
            {
                TempData["Error"] = "Səbət boşdur! Heç nə seçilməyib.";
                return RedirectToAction("Index");
            }

            // Bütün bu məhsullar eyni satış aktına (çekə) aid olsun deyə, eyni saniyəni qeyd edirik
            DateTime saleTime = DateTime.Now;
            decimal grandTotal = 0;

            for (int i = 0; i < productIds.Length; i++)
            {
                int pId = productIds[i];
                int qty = quantities[i];

                var product = _context.Products.Find(pId);

                if (product != null && product.Stock >= qty)
                {
                    decimal totalPrice = product.Price * qty;
                    grandTotal += totalPrice;

                    // Stoku azaltmaq
                    product.Stock -= qty;

                    // Satışı qeyd etmək
                    _context.Sales.Add(new Sale
                    {
                        ProductId = pId,
                        Quantity = qty,
                        TotalPrice = totalPrice,
                        SaleDate = saleTime // Hamısında eyni tarix/saat olacaq ki, birləşdirə bilək
                    });
                }
            }

            _context.SaveChanges();
            TempData["Success"] = $"Satış uğurla təsdiqləndi! Yekun Məbləğ: {grandTotal} ₼";
            return RedirectToAction("Index");
        }
    }
}