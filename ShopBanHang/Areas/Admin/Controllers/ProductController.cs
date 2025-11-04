using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShopBanHang.Models;
using ShopBanHang.Areas.Admin.Models;
using ShopBanHang.Areas.Admin.Middleware;
using Microsoft.EntityFrameworkCore; // *** Thêm using này ***
using System.Threading.Tasks;
using ShopBanHang.Data; // Đảm bảo using này tồn tại
using System.Collections.Generic;
using System.IO;
using System;
using System.Linq;

namespace ShopBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthorize]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context; // *** Đã inject đúng ***
        private readonly IWebHostEnvironment _webHostEnvironment; // *** Đã inject đúng ***

        public ProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // Action Index() đã đúng
        public async Task<IActionResult> Index()
        {
            try
            {
                var allProducts = await _context.Products
                                                .Include(p => p.Category) // Tải kèm Category
                                                .ToListAsync();
                return View(allProducts);
            }
            catch (Exception ex)
            {
                // *** Sử dụng ToString() để log chi tiết hơn khi debug ***
                Console.WriteLine($"Error loading products: {ex.ToString()}");
                TempData["ErrorMessage"] = "Không thể tải danh sách sản phẩm.";
                return View(new List<Product>());
            }
        }

        // Action Create GET đã đúng
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesDropdown();
            return View(new ProductCreateViewModel());
        }

        // Action Create POST - Sửa lại phần lưu vào DB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            // *** Xóa `.Include(p => p.Category)` vì không cần thiết khi chỉ kiểm tra ModelState ***
            if (ModelState.IsValid)
            {
                var imageUrls = new List<string>(); // Giữ lại logic xử lý ảnh
                string thumbnailImageUrl = null;

                if (model.Images != null && model.Images.Any())
                {
                    string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                    Directory.CreateDirectory(uploadFolder);

                    var now = DateTime.Now;
                    string timestamp = now.ToString("yyyy_MM_dd_HH_mm_ss");
                    int index = 1;

                    foreach (var imageFile in model.Images)
                    {
                        if (imageFile.Length > 0) // Thêm kiểm tra file không rỗng
                        {
                            string fileExtension = Path.GetExtension(imageFile.FileName);
                            string uniqueFileName = $"{timestamp}_{index}{fileExtension}";
                            index++;
                            string filePath = Path.Combine(uploadFolder, uniqueFileName);

                            try
                            {
                                using (var fileStream = new FileStream(filePath, FileMode.Create))
                                {
                                    await imageFile.CopyToAsync(fileStream);
                                }
                                imageUrls.Add(Path.Combine("/images/products/", uniqueFileName).Replace("\\", "/")); // Lưu đường dẫn tương đối
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"File upload error: {ex.ToString()}");
                                ModelState.AddModelError("", $"Lỗi khi tải lên tệp: {imageFile.FileName}");
                                await PopulateCategoriesDropdown(model.maLoaiDen);
                                return View(model); // Trả về view nếu upload lỗi
                            }
                        }
                    }
                    thumbnailImageUrl = imageUrls.FirstOrDefault();
                }
                // *** Xóa dòng [Required] trên Images trong ViewModel nếu ảnh không bắt buộc ***
                // Nếu ảnh bắt buộc mà không có ảnh nào, ModelState.IsValid sẽ là false và không vào đây

                // Ánh xạ ViewModel sang Entity Product (Đã đúng)
                var product = new Product
                {
                    TenSP = model.TenSP,
                    DonGia = model.DonGia,
                    DonGiaKhuyenMai = model.DonGiaKhuyenMai,
                    HinhAnh = thumbnailImageUrl, // Chỉ lưu ảnh đại diện vào bảng Product
                    MoTa = model.MoTa,
                    mauSac = model.mauSac,
                    maLoaiDen = model.maLoaiDen, // Khóa ngoại
                    kichThuoc = model.kichThuoc,
                    thuongHieu = model.thuongHieu,
                    so_Luong_Ton = model.so_Luong_Ton,
                    trangThai = model.trangThai
                    // Nếu bạn cần lưu tất cả imageUrls, cần tạo bảng ProductImage riêng
                };

                try
                {
                    // *** THAY ĐỔI: Sử dụng EF Core để thêm sản phẩm ***
                    _context.Products.Add(product); // Thêm entity vào DbSet
                    await _context.SaveChangesAsync(); // Lưu thay đổi vào CSDL

                    TempData["SuccessMessage"] = "Thêm sản phẩm mới thành công!";
                    return RedirectToAction(nameof(Index)); // Sử dụng nameof cho an toàn
                }
                catch (DbUpdateException dbEx) // Bắt lỗi cụ thể của EF Core
                {
                    Console.WriteLine($"Database update error: {dbEx.InnerException?.Message ?? dbEx.Message}");
                    ModelState.AddModelError("", "Lỗi khi lưu vào cơ sở dữ liệu. Vui lòng kiểm tra lại dữ liệu.");
                }
                catch (Exception ex) // Bắt lỗi chung
                {
                    Console.WriteLine($"Error saving product: {ex.ToString()}");
                    ModelState.AddModelError("", "Đã xảy ra lỗi không mong muốn khi lưu sản phẩm.");
                }
            }

            // Nếu model không hợp lệ hoặc lưu lỗi, tải lại dropdown và hiển thị lại form
            await PopulateCategoriesDropdown(model.maLoaiDen);
            return View(model);
        }

        // Hàm helper - Sửa lại để dùng EF Core
        private async Task PopulateCategoriesDropdown(object? selectedCategory = null) // Thêm "?" cho phép null
        {
            try
            {
                // *** THAY ĐỔI: Sử dụng _context để lấy categories ***
                var categories = await _context.Categories
                                             .OrderBy(c => c.TenLoaiSp) // Sắp xếp theo tên
                                             .ToListAsync();
                // *** Đảm bảo tên thuộc tính "MaLoaiSp", "TenLoaiSp" khớp với Model Category.cs ***
                ViewBag.Categories = new SelectList(categories, "MaLoaiSp", "TenLoaiSp", selectedCategory);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading categories for dropdown: {ex.ToString()}");
                ViewBag.Categories = new SelectList(Enumerable.Empty<SelectListItem>()); // Trả về danh sách rỗng nếu lỗi
                TempData["ErrorMessage"] = "Không thể tải danh sách loại sản phẩm."; // Thông báo lỗi
            }
        }
    }
}