using System;
using System.Collections.Generic;

namespace _02_BaiTap.Models;

public partial class GioHang
{
    public int MaSp { get; set; }

    public int MaKh { get; set; }

    public int SoLuong { get; set; }

    public decimal? TongTien { get; set; }

    public bool TrangThai { get; set; }

    public virtual KhachHang MaKhNavigation { get; set; } = null!;

    public virtual Product MaSpNavigation { get; set; } = null!;
}
