using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _02_BaiTap.Models;

public partial class Product
{
    public int MaSp { get; set; }

    public string? MaSpCode { get; set; }


    public string? TenSp { get; set; }

    public decimal DonGia { get; set; }


    public decimal? DonGiaKhuyenMai { get; set; }

    public String? HinhAnh { get; set; }

    public string? MoTa { get; set; }

    public int MaLoaiDen { get; set; }

    public string? VatLieu { get; set; }

    public string? MauSac { get; set; }

    public string? KichThuoc { get; set; }

    public string? ThuongHieu { get; set; }

    public bool? TrangThai { get; set; }

    public int SoLuongTon { get; set; }

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual LoaiSanPham MaLoaiDenNavigation { get; set; } = null!;
}
