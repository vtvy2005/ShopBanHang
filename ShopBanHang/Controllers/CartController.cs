using Microsoft.AspNetCore.Mvc;
using ShopBanHang.Models; // Namespace Models của bạn
using Microsoft.EntityFrameworkCore; // *** THÊM using này ***
using ShopBanHang.Data; // *** THÊM using cho DbContext của bạn ***
using System.Collections.Generic;
using System.Linq; // *** THÊM using này ***
using System.Threading.Tasks;
using System;

// namespace ShopBanHang.Controllers // Đảm bảo đúng namespace
// {
public class CartController : Controller
{
    // *** THAY ĐỔI: Inject ApplicationDbContext ***
    private readonly ApplicationDbContext _context;

    // *** THAY ĐỔI: Constructor nhận ApplicationDbContext ***
    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [Route("api/cart/products")]
    public async Task<IActionResult> GetCartProducts([FromBody] List<int> productIds)
    {
        if (productIds == null || !productIds.Any())
        {
            return Ok(new List<Product>());
        }

        try
        {
            // *** THAY ĐỔI: Sử dụng _context thay vì _dbHelper ***
            var products = await _context.Products // Giả sử DbSet tên là Products
                                         .Where(p => productIds.Contains(p.MaSP))
                                         .ToListAsync();
            return Ok(products);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetCartProducts API: {ex.Message}");
            return StatusCode(500, "An error occurred while fetching cart products.");
        }
    }
}
// }