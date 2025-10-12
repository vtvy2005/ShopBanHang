//Thanh Vỹ - Controller xử lý giỏ hàng - 8/10/2025
using _02_BaiTap.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace _02_BaiTap.Controllers
{
    public class CartController : Controller
    {
        private readonly CartModel _cartModel;
        public CartController(CartModel cartModell)
        {
            _cartModel = cartModell;
        }

        

        public  IActionResult CartCustom(int id)
        {
            var gh =  _cartModel.dsgh(id);


            return View(gh);
        }

        [HttpPost]
        public IActionResult addToCart([FromBody] Cart cart)
        {
            Console.WriteLine("Gọi hàm thêm sp vào giỏ");
            Console.WriteLine($"Dữ liệu nhận được: {JsonSerializer.Serialize(cart)}");
            bool result = _cartModel.addToCart(cart);
            if (result)
                return Ok("Thêm sản phẩm thành công");
            else
                return BadRequest("Thêm sản phẩm không thành công");
        }



        [HttpPost]
        public IActionResult removeFromCart([FromBody] Cart cart)
        {
            Console.WriteLine("Gọi hàm xóa sản phẩm khỏi giỏ hàng");
            Console.WriteLine($"Dữ liệu nhận được: {JsonSerializer.Serialize(cart)}");

            bool result = _cartModel.removeFromCart(cart);

            if (result)
                return Ok("Xóa sản phẩm khỏi giỏ hàng thành công!");
            else
                return BadRequest("Xóa sản phẩm thất bại!");
        }


    }
}
