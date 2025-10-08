using System.Diagnostics;
using _02_BaiTap.Models;
using Microsoft.AspNetCore.Mvc;

namespace _02_BaiTap.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
