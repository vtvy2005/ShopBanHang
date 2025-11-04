using Microsoft.AspNetCore.Mvc;
using ShopBanHang.Models; // Namespace for Category model
using ShopBanHang.Data; // Namespace for ApplicationDbContext
using System.Threading.Tasks;
using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations; // Needed for EF Core specifics if any

namespace ShopBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/admin/[controller]")] // Route chung cho controller này
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context; // Inject DbContext

        public CategoryController(ApplicationDbContext context) // Updated constructor
        {
            _context = context;
        }

        // DTO for creating a category
        public class CategoryCreateDto
        {
            // Assuming your Category model has a 'Name' property
            [Required(ErrorMessage = "Tên danh mục không được để trống.")]
            public string TenLoaiSP { get; set; }
        }

        [HttpPost("create")] // Route sẽ là /api/admin/category/create
        public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateDto dto)
        {
            // ModelState validation handles the Required attribute check
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Returns detailed validation errors
            }

            try
            {
                // Map DTO to the Category entity
                var newCategory = new Category
                {
                    // Map TenLoaiSP to the corresponding property in your Category model (e.g., Name)
                    TenLoaiSp = dto.TenLoaiSP
                    // Set other default properties if necessary
                };

                // Add to DbContext and Save
                _context.Categories.Add(newCategory); // Assuming DbSet is named Categories
                await _context.SaveChangesAsync();

                // Return the created category (EF Core automatically populates the ID after saving)
                // Use CreatedAtAction for proper RESTful response if you have a GetById endpoint
                return Ok(newCategory);
            }
            catch (DbUpdateException dbEx) // Catch specific database update errors
            {
                // Log detailed error
                Console.WriteLine($"Database update error: {dbEx.InnerException?.Message ?? dbEx.Message}");
                return StatusCode(500, "Lỗi khi lưu vào cơ sở dữ liệu.");
            }
            catch (Exception ex)
            {
                // Log general error
                Console.WriteLine($"Server error: {ex.Message}");
                return StatusCode(500, "Lỗi máy chủ nội bộ.");
            }
        }
    }
}