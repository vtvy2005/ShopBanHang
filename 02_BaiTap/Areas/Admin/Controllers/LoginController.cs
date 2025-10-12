using Microsoft.AspNetCore.Mvc;

namespace _02_BaiTap.Areas.Admin.Controllers
{
    [Area("admin")]//Khai Báo Controller thuôcj về admin
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
