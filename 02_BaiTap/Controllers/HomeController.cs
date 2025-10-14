
﻿// Trong Tinh

using _02_BaiTap.Models;

using System.Diagnostics;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace _02_BaiTap.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductModel _pModel;

        

        public HomeController(ProductModel pModel)
        {
            _pModel = pModel;
        }

        public IActionResult Index()
        {
            // Trong Tinh - 11/10/2025
            //var danhSach = _pModel.dssp()
            //                   .Take(8) // chỉ lấy 8 sản phẩm đầu tiên
            //                   .ToList();

            //return View(danhSach);

            return View(); // trong do dung view component

        }
        public  IActionResult Single(string id)
        {
            var sanPham =  _pModel.spTheoId(id);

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
    }
}
