using Microsoft.AspNetCore.Mvc;

namespace _02_BaiTap.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Contact()
        {
            return View();
        }
    }
}
