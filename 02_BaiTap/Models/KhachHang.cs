using System;
using System.Collections.Generic;

namespace _02_BaiTap.Models;

public partial class KhachHang
{
    public int MaKh { get; set; }

    public string? MaKhCode { get; set; }

    public int? MaAccount { get; set; }

    public string TenKh { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? GioiTinh { get; set; }

    public string? Feedback { get; set; }

    public bool TrangThai { get; set; }

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual Account? MaAccountNavigation { get; set; }
}
