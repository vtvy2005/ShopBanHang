using Microsoft.AspNetCore.Mvc;

namespace _02_BaiTap.Areas.Admin.Controllers
{
    [Area("admin")]//Khai Báo Controller thuộc về admin
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Flot()
        {
            return View();
        }
        public IActionResult Morriss()
        {
            return View();

        }
        public IActionResult Blank()
        {
            return View();
        }
        public IActionResult Forms()
        {
            return View();
        }
        public IActionResult grid()
        {
            return View();
        }
        public IActionResult Button()
        {
            return View();
        }
        public IActionResult Table()
        {
            return View();
        }
        public IActionResult Icons()
        {
            return View();
        }
        public IActionResult Notifications()
        {
            return View();
        }
        public IActionResult TypoGraphy()
        {
            return View();
        }

        public IActionResult Panels()
        {
            return View();
        }
    }
}
