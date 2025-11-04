using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
// using ShopBanHang.Models; // Namespace này ?ã ???c dùng ? d??i
using ShopBanHang.Models; // ??m b?o namespace này ch?a ErrorViewModel
// Không c?n using ShopBanHang.Data vì không dùng DbContext ? ?ây

namespace ShopBanHang.Controllers // Gi? ??nh namespace là ShopBanHang.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        // Không c?n inject ApplicationDbContext n?u Controller này không thao tác tr?c ti?p v?i DB

        // Constructor ch? c?n inject ILogger
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // N?u trang ch? c?n hi?n th? s?n ph?m, b?n s? inject DbContext
            // và l?y d? li?u ? ?ây. Ví d?:
            // var products = await _context.Products.Take(10).ToListAsync();
            // return View(products);
            return View(); // Tr? v? View n?u không c?n d? li?u t? DB
        }

        // Action này dùng ?? hi?n th? trang l?i khi có v?n ??
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}