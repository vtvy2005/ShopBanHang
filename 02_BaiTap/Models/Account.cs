using System;
using System.Collections.Generic;

namespace _02_BaiTap.Models;

public partial class Account
{
    public int Id { get; set; }

    public string? IdCode { get; set; }

    public string UserName { get; set; } = null!;

    public string Pass { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool TrangThai { get; set; }

    public string? Session { get; set; }

    public virtual ICollection<KhachHang> KhachHangs { get; set; } = new List<KhachHang>();
}
