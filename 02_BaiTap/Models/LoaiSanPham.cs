using System;
using System.Collections.Generic;

namespace _02_BaiTap.Models;

public partial class LoaiSanPham
{
    public int MaLoaiSp { get; set; }

    public string? MaLoaiSpCode { get; set; }

    public string TenLoaiSp { get; set; } = null!;

    public bool TrangThai { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
