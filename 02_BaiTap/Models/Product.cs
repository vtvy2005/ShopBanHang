//Thanh Vỹ - Model sản phẩm - 8/10/2025
namespace _02_BaiTap.Models
{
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

        public string? tenLoaiSP { get; set; }


      
    }
}
