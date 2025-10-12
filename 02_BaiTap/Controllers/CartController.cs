//Thanh Vỹ - Controller xử lý giỏ hàng - 8/10/2025
using Microsoft.AspNetCore.Mvc;

namespace _02_BaiTap.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
