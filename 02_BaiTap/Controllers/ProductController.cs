//Thanh Vỹ - Controller sản phẩm - 8/10/2025
// TrongTinh - Controller - 9/10/2025

using _02_BaiTap.Models;
using Microsoft.AspNetCore.Mvc;

namespace _02_BaiTap.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductModel _pModel;

        public ProductController(ProductModel pModel)

        {
            _pModel = pModel;
        }

        public IActionResult Index()
        {

            //var danhSach = _pModel.dssp();
            //return View(danhSach);
            return View();
        }


        public IActionResult Detail(string id)
        {
            var sanPham = _pModel.spTheoId(id);

            var danhSachKhac = _pModel.dssp()
                          .Take(4)
                          .ToList();

            var vm = new SingleProduct
            {
                sp = sanPham,
                splq = danhSachKhac
            };
            return View(vm);
        }
        public IActionResult List()
        {
            return View();
        }
    }
}

