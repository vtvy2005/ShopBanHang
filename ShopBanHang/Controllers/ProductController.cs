using Microsoft.AspNetCore.Mvc;
using ShopBanHang.Models; // Đảm bảo namespace này chứa Product, Category
using Microsoft.EntityFrameworkCore;
using ShopBanHang.Data; // Đảm bảo namespace này chứa ApplicationDbContext
using System.Linq; // Cần thiết cho LINQ methods như Take()
using System.Threading.Tasks; // Cần thiết cho async/await
using System; // Cần thiết cho Exception

namespace BaiTap_Luyen.Controllers // Hoặc namespace đúng của Controller này
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Action cho trang chi tiết sản phẩm
        public async Task<IActionResult> Single(int id)
        {
            var product = await _context.Products
                                        // *** SỬA Ở ĐÂY: Thêm 'Category' ***
                                        .Include(p => p.Category)
                                        .FirstOrDefaultAsync(p => p.MaSP == id); // Tìm theo khóa chính MaSP

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // === API ENDPOINTS ===

        [HttpGet]
        // Thêm :int để rõ ràng hơn (như đã sửa ở lần trước)
        [Route("api/products/{id:int}")]
        public async Task<IActionResult> GetProductApi(int id)
        {
            try
            {
                // Sử dụng FindAsync vì MaSP là khóa chính
                var product = await _context.Products.FindAsync(id);

                if (product == null)
                {
                    return NotFound();
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetProductApi(id={id}): {ex.ToString()}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet]
        [Route("api/products")]
        public async Task<IActionResult> GetProductsApi([FromQuery] int take = 0)
        {
            try
            {
                IQueryable<Product> query = _context.Products;

                if (take > 0)
                {
                    query = query.Take(take);
                }

                var products = await query.ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetProductsApi(take={take}): {ex.ToString()}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet]
        [Route("api/categories")]
        public async Task<IActionResult> GetCategoriesApi()
        {
            try
            {
                var categories = await _context.Categories.ToListAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetCategoriesApi: {ex.ToString()}");
                return StatusCode(500, "Internal server error.");
            }
        }
    }
}