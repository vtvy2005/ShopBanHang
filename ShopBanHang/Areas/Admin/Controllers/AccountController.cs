using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient; // No longer needed
using Microsoft.AspNetCore.Http;
using BCrypt.Net;
using System.Threading.Tasks; // Added for async operations
using ShopBanHang.Data; // Added: Namespace for ApplicationDbContext
using ShopBanHang.Models; // Added: Namespace for Account model
using Microsoft.EntityFrameworkCore; // Added for EF Core methods like FirstOrDefaultAsync

namespace ShopBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        // Inject ApplicationDbContext instead of IConfiguration for DB access
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context) // Updated constructor
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Check session using the key set in the POST action ("AdminUser")
            if (HttpContext.Session.GetString("AdminUser") != null)
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Good practice to keep this
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập tài khoản và mật khẩu.";
                return View();
            }

            try
            {
                // 1. Find account by Username using EF Core
                // Assuming TrangThai maps to an IsActive property or similar
                // Assuming Pass maps to a PasswordHash property
                var account = await _context.Accounts // Assuming DbSet is named Accounts
                                    .FirstOrDefaultAsync(a => a.UserName == username /* && a.IsActive == true */); // Add status check if needed

                // 2. If account found...
                if (account != null)
                {
                    // 3. Verify password using BCrypt
                    // Assuming the password stored in DB is named 'PasswordHash' or similar
                    bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, account.Pass); // Use the correct property name for the hash

                    if (isPasswordCorrect)
                    {
                        // Password correct, set session
                        // Use consistent and meaningful session keys
                        HttpContext.Session.SetString("AdminUser", account.UserName);
                        HttpContext.Session.SetInt32("AdminUserId", account.Id); // Example: store user ID
                        // HttpContext.Session.SetString("AdminRole", account.Role); // Store role if needed

                        return RedirectToAction("Index", "Home", new { area = "Admin" });
                    }
                }

                // 4. If account not found OR password incorrect
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
                return View();
            }
            catch (Exception ex) // Catch potential DB errors
            {
                // Log the exception (using a proper logging framework is recommended)
                Console.WriteLine($"Login Error: {ex.Message}");
                ViewBag.Error = "Đã xảy ra lỗi trong quá trình đăng nhập.";
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Clear all session data
            return RedirectToAction("Login", "Account", new { area = "Admin" });
        }
    }
}