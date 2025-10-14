//Lê Công Định ngày 9/10
using Microsoft.AspNetCore.Mvc;
using _02_BaiTap.Models;
using Microsoft.EntityFrameworkCore;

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


        public async Task<IActionResult> Delete(int id)
        {
            // tìm sản phẩm theo khóa chính thực tế (ví dụ MaSp)
            var product = await _context.Products.FirstOrDefaultAsync(p => p.MaSP == id);

            if (product == null)
            {
                TempData["error"] = "Không tìm thấy sản phẩm để xóa";
                return RedirectToAction("Index");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            TempData["success"] = "Xóa sản phẩm thành công";

            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Console.WriteLine($"👉 ID nhận vào: {id}");
            var product = await _context.Products.FirstOrDefaultAsync(p => p.MaSP == id);

            if (product == null)
            {
                Console.WriteLine("❌ Không tìm thấy sản phẩm trong DB!");
                TempData["error"] = "Không tìm thấy sản phẩm để sửa!";
                return RedirectToAction("Index");
            }

            Console.WriteLine($"✅ Đã tìm thấy sản phẩm: {product.TenSP}");
            return View(product);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            Console.WriteLine($"👉 Nhận được yêu cầu sửa sản phẩm ID: {id}");
            Console.WriteLine($"👉 Model nhận được: {product.MaSP} - {product.TenSP}");

            // 🧠 B1: Kiểm tra xem dữ liệu model có hợp lệ không
            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ ModelState KHÔNG hợp lệ. Danh sách lỗi:");

                // In ra toàn bộ lỗi để debug
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    foreach (var error in state.Errors)
                    {
                        Console.WriteLine($"   - {key}: {error.ErrorMessage}");
                    }
                }

                // Trả lại form Edit kèm dữ liệu để người dùng sửa
                return View(product);
            }

            // 🧠 B2: Kiểm tra ID có khớp không
            if (id != product.MaSP)
            {
                TempData["error"] = "Sai mã sản phẩm!";
                Console.WriteLine("❌ Sai mã sản phẩm!");
                return RedirectToAction("Index");
            }

            // 🧠 B3: Lấy sản phẩm trong DB ra
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                TempData["error"] = "Không tìm thấy sản phẩm trong CSDL!";
                Console.WriteLine("❌ Không tìm thấy sản phẩm trong DB!");
                return RedirectToAction("Index");
            }

            // 🧠 B4: Cập nhật lại dữ liệu
            existingProduct.TenSP = product.TenSP;
            existingProduct.maLoaiDen = product.maLoaiDen;
            existingProduct.thuongHieu = product.thuongHieu;
            existingProduct.kichThuoc = product.kichThuoc;
            existingProduct.vatLieu = product.vatLieu;
            existingProduct.mauSac = product.mauSac;
            existingProduct.DonGia = product.DonGia;
            existingProduct.DonGiaKhuyenMai = product.DonGiaKhuyenMai;
            existingProduct.MoTa = product.MoTa;
            existingProduct.so_Luong_Ton = product.so_Luong_Ton;
            existingProduct.trangThai = product.trangThai;

            // 🧠 B5: Lưu thay đổi vào database
            try
            {
                await _context.SaveChangesAsync();
                TempData["success"] = "✅ Cập nhật sản phẩm thành công!";
                Console.WriteLine("✅ Đã cập nhật sản phẩm thành công!");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi khi lưu thay đổi!";
                Console.WriteLine($"❌ Lỗi khi lưu: {ex.Message}");
                return View(product);
            }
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
