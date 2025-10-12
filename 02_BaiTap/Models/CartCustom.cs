namespace _02_BaiTap.Models
{
    public class CartCustom
    {
        public int MaSP { get; set; }

        public string? tenKH { get; set; }
        public string? TenSP { get; set; }
        public string? HinhAnh { get; set; }

        public decimal? DonGia { get; set; }

        public decimal? DonGiaKhuyenMai { get; set; }

        public string? kichThuoc { get; set; }

        public int maLoaiDen { get; set; }

        public string? thuongHieu { get; set; }

        public int? soLuong { get; set; }

        public decimal? TongTien { get; set; }


        public bool TrangThai { get; set; }


    }
}
