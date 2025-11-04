using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopBanHang.Models // Hoặc namespace đúng
{
    [Table("loaiSanPham")] // Đảm bảo tên bảng khớp CSDL
    public class Category
    {
        [Key]
        [Display(Name = "Mã loại sản phẩm")]
        public int MaLoaiSp { get; set; } // Khóa chính

        // public string? MaLoaiSpCode { get; set; } // <-- XÓA HOẶC COMMENT DÒNG NÀY

        [Required(ErrorMessage = "Vui lòng nhập tên loại sản phẩm")]
        [Display(Name = "Tên loại sản phẩm")]
        [StringLength(100)]
        public string? TenLoaiSp { get; set; } // Tên loại

        [Display(Name = "Trạng thái")]
        public bool TrangThai { get; set; }

        // Navigation property (nếu bạn đã thêm)
        public virtual ICollection<Product>? Products { get; set; }
    }
}