using Microsoft.EntityFrameworkCore;
using ShopBanHang.Models;

namespace ShopBanHang.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Account> Accounts { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // *** THÊM CẤU HÌNH NÀY CHO BẢNG CÓ TRIGGER ***
            modelBuilder.Entity<Product>(entity =>
            {
                // Chỉ định lại tên bảng (nếu cần, nhưng bạn đã dùng [Table] attribute rồi)
                // entity.ToTable("Produc");

                // Yêu cầu EF Core không sử dụng mệnh đề OUTPUT cho bảng này
                entity.ToTable(tb => tb.UseSqlOutputClause(false));

                // Cấu hình khóa chính (nếu tên khác Id)
                entity.HasKey(e => e.MaSP);

                // Cấu hình cột tính toán (nếu bạn chưa dùng attribute trong Model)
                // entity.Property(e => e.MaSP_Code)
                //       .HasComputedColumnSql("SQL_TINH_TOAN_O_DAY"); // Thay bằng công thức tính trong DB nếu có

                // Cấu hình mối quan hệ (nếu chưa dùng attribute trong Model)
                // entity.HasOne(d => d.Category)
                //       .WithMany(p => p.Products)
                //       .HasForeignKey(d => d.maLoaiDen);
            });

            // Thêm cấu hình cho các entity khác nếu cần
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("loaiSanPham"); // Chỉ định tên bảng Category
                entity.HasKey(e => e.MaLoaiSp); // Chỉ định khóa chính
                entity.ToTable(tb => tb.UseSqlOutputClause(false)); // Áp dụng nếu bảng này cũng có trigger
            });

            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("Account"); // Chỉ định tên bảng Account
                entity.HasKey(e => e.Id); // Chỉ định khóa chính
                entity.ToTable(tb => tb.UseSqlOutputClause(false)); // Áp dụng nếu bảng này cũng có trigger
            });

            // ... các cấu hình khác ...
        }
    }
}