//Lê Công Định ngày 9/10
using Microsoft.AspNetCore.Mvc;
using _02_BaiTap.Models;
namespace _02_BaiTap.Areas.Admin.Controllers
{
    
    

    [Area("admin")] //Khai báo Controller thuộc về admin
    public class ProductController : Controller
    {
        DbShopLightContext db = new DbShopLightContext();
        private readonly DbShopLightContext _context;//dùng để thêm xóa sửa truy vâns đến SQL
        private readonly IWebHostEnvironment _env;//dùng để lưu dữ liệu 
        public ProductController(DbShopLightContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()

        {
            List<Product> Products= _context.Products.ToList();//tuy vấn đến db product
            return View(Products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> Create(Product product) // IFormFile? ImageFile
        {
            //// In ra console để xem có nhận được dữ liệu từ form không
            //Console.WriteLine($"Tên SP: {product.TenSp}");
            Console.WriteLine($"DonGia {product.DonGia}");
            //Console.WriteLine($"Thương hiệu: {product.ThuongHieu}");
            //Console.WriteLine($"Loại SP: {product.MaLoaiDen}");

            if (!ModelState.IsValid)
            {
                
                _context.Add(product);
                _context.SaveChanges();
                TempData["success"] = "Thêm sản phẩm thành công";
                return RedirectToAction("Index");
            }
            return View(product);

            //// Nếu có ảnh thì lưu
            //if (ImageFile != null && ImageFile.Length > 0)
            //{ 
            //    string uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            //    if (!Directory.Exists(uploadsFolder))
            //    {
            //        Directory.CreateDirectory(uploadsFolder);
            //    }

            //    string uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
            //    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            //    using (var fileStream = new FileStream(filePath, FileMode.Create))
            //    {
            //        ImageFile.CopyTo(fileStream);
            //    }
            //    product.HinhAnh = "/images/" + uniqueFileName;
            //}

            

            //Console.WriteLine("✅ Đã thêm sản phẩm thành công!");
            //return RedirectToAction("Index");
        }



        public IActionResult Edit()
        {
            return View();
        }
        

        //// Hiển thị xác nhận xóa
        //[HttpGet]
        //public IActionResult Delete(String? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var product = _context.Products.FirstOrDefault(p => p.TenSp == id);
        //    if (product == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(product); // Hiển thị trang xác nhận xóa
        //}

        //// Xử lý khi người dùng bấm xác nhận xóa
        //[HttpPost, ActionName("Delete")]
       
        //public IActionResult DeleteConfirmed(int id)
        //{
        //    var product = _context.Products.Find(id);
        //    if (product != null)
        //    {
        //        _context.Products.Remove(product);
        //        _context.SaveChanges();
        //    }
        //    return RedirectToAction("Index");
        //}
    }
}
