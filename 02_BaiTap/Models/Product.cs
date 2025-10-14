//Thanh Vỹ - Model sản phẩm - 8/10/2025
using System.ComponentModel.DataAnnotations.Schema;
namespace _02_BaiTap.Models
{
    [Table("Produc")]
    public class Product
    {
        public int MaSP { get; set; }
        public string? MaSP_Code { get; set; }
        public string? TenSP { get; set; }
        public decimal? DonGia { get; set; }
        public decimal? DonGiaKhuyenMai { get; set; }
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }
        public string? mauSac { get; set; }
        public int maLoaiDen { get; set; }
        public string? kichThuoc { get; set; }
        public string? thuongHieu { get; set; }
        public int so_Luong_Ton { get; set; }
        public bool trangThai { get; set; }
        public string? vatLieu { get; set; }
        public string? tenLoaiSP { get; set; }
        public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

        public virtual LoaiSanPham? MaLoaiDenNavigation { get; set; }


    }
}