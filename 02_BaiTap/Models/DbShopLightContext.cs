//using System;
//using System.Collections.Generic;
//using Microsoft.EntityFrameworkCore;

//namespace _02_BaiTap.Models;

//public partial class DbShopLightContext : DbContext
//{
//    public DbShopLightContext()
//    {
//    }

//    public DbShopLightContext(DbContextOptions<DbShopLightContext> options)
//        : base(options)
//    {
//    }

//    public virtual DbSet<Account> Accounts { get; set; }

//    public virtual DbSet<GioHang> GioHangs { get; set; }

//    public virtual DbSet<KhachHang> KhachHangs { get; set; }

//    public virtual DbSet<LoaiSanPham> LoaiSanPhams { get; set; }

//    public virtual DbSet<Product> Products { get; set; }



//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        modelBuilder.Entity<Account>(entity =>
//        {
//            entity.HasKey(e => e.Id).HasName("PK_account");

//            entity.ToTable("Account");

//            entity.HasIndex(e => e.UserName, "UQ_account_userName").IsUnique();

//            entity.HasIndex(e => e.IdCode, "UQ_id_Code").IsUnique();

//            entity.Property(e => e.Id).HasColumnName("id");
//            entity.Property(e => e.IdCode)
//                .HasMaxLength(5)
//                .IsUnicode(false)
//                .HasComputedColumnSql("('TK'+right('000'+CONVERT([varchar](3),[id]),(3)))", true)
//                .HasColumnName("id_Code");
//            entity.Property(e => e.Pass)
//                .HasMaxLength(100)
//                .IsUnicode(false)
//                .HasColumnName("pass");
//            entity.Property(e => e.Role)
//                .HasMaxLength(20)
//                .IsUnicode(false)
//                .HasColumnName("role");
//            entity.Property(e => e.Session)
//                .HasMaxLength(255)
//                .IsUnicode(false)
//                .HasColumnName("session");
//            entity.Property(e => e.TrangThai)
//                .HasDefaultValue(true)
//                .HasColumnName("trangThai");
//            entity.Property(e => e.UserName)
//                .HasMaxLength(50)
//                .IsUnicode(false)
//                .HasColumnName("userName");
//        });

//        modelBuilder.Entity<GioHang>(entity =>
//        {
//            entity.HasKey(e => new { e.MaSp, e.MaKh, e.TrangThai }).HasName("PK_GIOHANG");

//            entity.ToTable("GioHang", tb =>
//                {
//                    tb.HasTrigger("trg_GioHang_CalculateTongTien");
//                    tb.HasTrigger("trg_GioHang_CheckTonKho");
//                });

//            entity.Property(e => e.MaSp).HasColumnName("maSP");
//            entity.Property(e => e.MaKh).HasColumnName("maKH");
//            entity.Property(e => e.TrangThai).HasDefaultValue(true);
//            entity.Property(e => e.SoLuong).HasColumnName("soLuong");
//            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");

//            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.GioHangs)
//                .HasForeignKey(d => d.MaKh)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_GIOHANG_khachHang");

//            entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.GioHangs)
//                .HasForeignKey(d => d.MaSp)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_GIOHANG_produc");
//        });

//        modelBuilder.Entity<KhachHang>(entity =>
//        {
//            entity.HasKey(e => e.MaKh).HasName("PK_khachHang");

//            entity.ToTable("KhachHang");

//            entity.HasIndex(e => e.Email, "UQ_khachHang_Email").IsUnique();

//            entity.HasIndex(e => e.MaKhCode, "UQ_maKH_Code").IsUnique();

//            entity.Property(e => e.MaKh).HasColumnName("maKH");
//            entity.Property(e => e.Address)
//                .HasMaxLength(255)
//                .HasColumnName("address");
//            entity.Property(e => e.Email)
//                .HasMaxLength(100)
//                .IsUnicode(false)
//                .HasColumnName("email");
//            entity.Property(e => e.Feedback).HasColumnName("feedback");
//            entity.Property(e => e.GioiTinh)
//                .HasMaxLength(10)
//                .HasColumnName("gioiTinh");
//            entity.Property(e => e.MaAccount).HasColumnName("maAccount");
//            entity.Property(e => e.MaKhCode)
//                .HasMaxLength(5)
//                .IsUnicode(false)
//                .HasComputedColumnSql("('KH'+right('000'+CONVERT([varchar](3),[maKH]),(3)))", true)
//                .HasColumnName("maKH_Code");
//            entity.Property(e => e.Phone)
//                .HasMaxLength(15)
//                .IsUnicode(false);
//            entity.Property(e => e.TenKh)
//                .HasMaxLength(100)
//                .HasColumnName("tenKH");
//            entity.Property(e => e.TrangThai)
//                .HasDefaultValue(true)
//                .HasColumnName("trangThai");

//            entity.HasOne(d => d.MaAccountNavigation).WithMany(p => p.KhachHangs)
//                .HasForeignKey(d => d.MaAccount)
//                .HasConstraintName("FK_khachHang_account");
//        });

//        modelBuilder.Entity<LoaiSanPham>(entity =>
//        {
//            entity.HasKey(e => e.MaLoaiSp).HasName("PK_loaiSanPham");

//            entity.ToTable("LoaiSanPham");

//            entity.HasIndex(e => e.MaLoaiSpCode, "UQ_loaiSanPham_Code").IsUnique();

//            entity.HasIndex(e => e.TenLoaiSp, "UQ_loaiSanPham_Ten").IsUnique();

//            entity.Property(e => e.MaLoaiSp).HasColumnName("maLoaiSP");
//            entity.Property(e => e.MaLoaiSpCode)
//                .HasMaxLength(6)
//                .IsUnicode(false)
//                .HasComputedColumnSql("('LSP'+right('000'+CONVERT([varchar](3),[maLoaiSP]),(3)))", true)
//                .HasColumnName("maLoaiSP_Code");
//            entity.Property(e => e.TenLoaiSp)
//                .HasMaxLength(100)
//                .HasColumnName("tenLoaiSP");
//            entity.Property(e => e.TrangThai)
//                .HasDefaultValue(true)
//                .HasColumnName("trangThai");
//        });

//        modelBuilder.Entity<Product>(entity =>
//        {
//            entity.HasKey(e => e.MaSP).HasName("PK_produc");

//            entity.ToTable("Product", tb => tb.HasTrigger("trg_produc_CheckGiaKhuyenMai"));

//            entity.HasIndex(e => e.MaSP_Code, "UQ_MaSP_Code").IsUnique();

//            entity.Property(e => e.MaSP).HasColumnName("MaSP");
//            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");
//            entity.Property(e => e.DonGiaKhuyenMai).HasColumnType("decimal(18, 0)");
//            entity.Property(e => e.HinhAnh)
//                .HasMaxLength(255)
//                .IsUnicode(false);
//            entity.Property(e => e.kichThuoc)
//                .HasMaxLength(50)
//                .HasColumnName("kichThuoc");
//            entity.Property(e => e.maLoaiDen).HasColumnName("maLoaiDen");
//            entity.Property(e => e.MaSP_Code)
//                .HasMaxLength(6)
//                .IsUnicode(false)
//                .HasComputedColumnSql("('SP'+right('0000'+CONVERT([varchar](4),[MaSP]),(4)))", true)
//                .HasColumnName("MaSP_Code");
//            entity.Property(e => e.mauSac)
//                .HasMaxLength(50)
//                .HasColumnName("mauSac");
//            entity.Property(e => e.so_Luong_Ton).HasColumnName("so_Luong_Ton");
//            entity.Property(e => e.TenSP)
//                .HasMaxLength(200)
//                .HasColumnName("TenSP");
//            entity.Property(e => e.thuongHieu)
//                .HasMaxLength(100)
//                .HasColumnName("thuongHieu");
//            entity.Property(e => e.trangThai)
//                .HasDefaultValue(true)
//                .HasColumnName("trangThai");
//            entity.Property(e => e.vatLieu).HasMaxLength(100);

//            entity.HasOne(d => d.MaLoaiDenNavigation).WithMany(p => p.Products)
//                .HasForeignKey(d => d.maLoaiDen)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_produc_loaiSanPham");
//        });

//        OnModelCreatingPartial(modelBuilder);
//    }

//    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
//}







using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace _02_BaiTap.Models;

public partial class DbShopLightContext : DbContext
{

    public DbShopLightContext()
    {
    }

    public DbShopLightContext(DbContextOptions<DbShopLightContext> options)
        : base(options)
    {
    }

    // DbSets for all entities
    public virtual DbSet<Account> Accounts { get; set; } = default!;
    public virtual DbSet<GioHang> GioHangs { get; set; } = default!;
    public virtual DbSet<KhachHang> KhachHangs { get; set; } = default!;
    public virtual DbSet<LoaiSanPham> LoaiSanPhams { get; set; } = default!;
    public virtual DbSet<Product> Products { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_account");
            entity.ToTable("Account");
            entity.HasIndex(e => e.UserName, "UQ_account_userName").IsUnique();
            entity.HasIndex(e => e.IdCode, "UQ_id_Code").IsUnique();
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasComputedColumnSql("('TK'+right('000'+CONVERT([varchar](3),[id]),(3)))", true)
                .HasColumnName("id_Code");
            entity.Property(e => e.Pass)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("pass");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("role");
            entity.Property(e => e.Session)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("session");
            entity.Property(e => e.TrangThai)
                .HasDefaultValue(true)
                .HasColumnName("trangThai");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("userName");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => new { e.MaSp, e.MaKh, e.TrangThai }).HasName("PK_GIOHANG");
            entity.ToTable("GioHang", tb =>
            {
                tb.HasTrigger("trg_GioHang_CalculateTongTien");
                tb.HasTrigger("trg_GioHang_CheckTonKho");
            });
            entity.Property(e => e.MaSp).HasColumnName("maSP");
            entity.Property(e => e.MaKh).HasColumnName("maKH");
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
            entity.Property(e => e.SoLuong).HasColumnName("soLuong");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");
            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.MaKh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GIOHANG_khachHang");
            entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.MaSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GIOHANG_produc");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKh).HasName("PK_khachHang");
            entity.ToTable("KhachHang");
            entity.HasIndex(e => e.Email, "UQ_khachHang_Email").IsUnique();
            entity.HasIndex(e => e.MaKhCode, "UQ_maKH_Code").IsUnique();
            entity.Property(e => e.MaKh).HasColumnName("maKH");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Feedback).HasColumnName("feedback");
            entity.Property(e => e.GioiTinh)
                .HasMaxLength(10)
                .HasColumnName("gioiTinh");
            entity.Property(e => e.MaAccount).HasColumnName("maAccount");
            entity.Property(e => e.MaKhCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasComputedColumnSql("('KH'+right('000'+CONVERT([varchar](3),[maKH]),(3)))", true)
                .HasColumnName("maKH_Code");
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.TenKh)
                .HasMaxLength(100)
                .HasColumnName("tenKH");
            entity.Property(e => e.TrangThai)
                .HasDefaultValue(true)
                .HasColumnName("trangThai");
            entity.HasOne(d => d.MaAccountNavigation).WithMany(p => p.KhachHangs)
                .HasForeignKey(d => d.MaAccount)
                .HasConstraintName("FK_khachHang_account");
        });

        modelBuilder.Entity<LoaiSanPham>(entity =>
        {
            entity.HasKey(e => e.MaLoaiSp).HasName("PK_loaiSanPham");
            entity.ToTable("LoaiSanPham");
            entity.HasIndex(e => e.MaLoaiSpCode, "UQ_loaiSanPham_Code").IsUnique();
            entity.HasIndex(e => e.TenLoaiSp, "UQ_loaiSanPham_Ten").IsUnique();
            entity.Property(e => e.MaLoaiSp).HasColumnName("maLoaiSP");
            entity.Property(e => e.MaLoaiSpCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComputedColumnSql("('LSP'+right('000'+CONVERT([varchar](3),[maLoaiSP]),(3)))", true)
                .HasColumnName("maLoaiSP_Code");
            entity.Property(e => e.TenLoaiSp)
                .HasMaxLength(100)
                .HasColumnName("tenLoaiSP");
            entity.Property(e => e.TrangThai)
                .HasDefaultValue(true)
                .HasColumnName("trangThai");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.MaSP).HasName("PK_produc");
            entity.ToTable("Produc", tb => tb.HasTrigger("trg_produc_CheckGiaKhuyenMai")); // <-- changed here
            entity.HasIndex(e => e.MaSP_Code, "UQ_MaSP_Code").IsUnique();
            entity.Property(e => e.MaSP).HasColumnName("MaSP");
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DonGiaKhuyenMai).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.kichThuoc)
                .HasMaxLength(50)
                .HasColumnName("kichThuoc");
            entity.Property(e => e.maLoaiDen).HasColumnName("maLoaiDen");
            entity.Property(e => e.MaSP_Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComputedColumnSql("('SP'+right('0000'+CONVERT([varchar](4),[MaSP]),(4)))", true)
                .HasColumnName("MaSP_Code");
            entity.Property(e => e.mauSac)
                .HasMaxLength(50)
                .HasColumnName("mauSac");
            entity.Property(e => e.so_Luong_Ton).HasColumnName("so_Luong_Ton");
            entity.Property(e => e.TenSP)
                .HasMaxLength(200)
                .HasColumnName("TenSP");
            entity.Property(e => e.thuongHieu)
                .HasMaxLength(100)
                .HasColumnName("thuongHieu");
            entity.Property(e => e.trangThai)
                .HasDefaultValue(true)
                .HasColumnName("trangThai");
            entity.Property(e => e.vatLieu).HasMaxLength(100);
            entity.Ignore(e => e.tenLoaiSP);
            entity.Ignore(e => e.vatLieu);
            entity.HasOne(d => d.MaLoaiDenNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.maLoaiDen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_produc_loaiSanPham");
        });


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}