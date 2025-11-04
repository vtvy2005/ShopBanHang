using ShopBanHang.Areas.Admin.Middleware;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Required for HttpContext.Session extensions

namespace ShopBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthorize] // Your custom authorization attribute
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Session check logic (already compatible with ASP.NET Core Session)
            if (HttpContext.Session.GetString("AdminUser") == null) // Use the correct session key
            {
                return RedirectToAction("Login", "Account", new { area = "Admin" });
            }

            // Optional: Anti-caching headers (ASP.NET Core might handle this differently or via attributes)
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            ViewBag.AdminName = HttpContext.Session.GetString("AdminUser"); // Use the correct session key
            return View();
        }

        // Other static page actions remain the same
        public IActionResult Blank() => View();
        public IActionResult Buttons() => View();
        public IActionResult Flot() => View();
        public IActionResult Morris() => View();
        public IActionResult Forms() => View();
        public IActionResult Grid() => View();
        public IActionResult Icons() => View();
        public IActionResult Notifications() => View();
        public IActionResult Panels() => View(); // Assuming Panels-wells maps here
        public IActionResult Tables() => View();
        public IActionResult Tygography() => View(); // Typo in original action name?
        public IActionResult ManageProduct() => View();
    }
}