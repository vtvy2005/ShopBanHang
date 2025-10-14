using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _02_BaiTap.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDonGia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Account",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_Code = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true, computedColumnSql: "('TK'+right('000'+CONVERT([varchar](3),[id]),(3)))", stored: true),
                    userName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    pass = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    role = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    trangThai = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    session = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_account", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "LoaiSanPham",
                columns: table => new
                {
                    maLoaiSP = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maLoaiSP_Code = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true, computedColumnSql: "('LSP'+right('000'+CONVERT([varchar](3),[maLoaiSP]),(3)))", stored: true),
                    tenLoaiSP = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    trangThai = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loaiSanPham", x => x.maLoaiSP);
                });

            migrationBuilder.CreateTable(
                name: "KhachHang",
                columns: table => new
                {
                    maKH = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    maKH_Code = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true, computedColumnSql: "('KH'+right('000'+CONVERT([varchar](3),[maKH]),(3)))", stored: true),
                    maAccount = table.Column<int>(type: "int", nullable: true),
                    tenKH = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    gioiTinh = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    feedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trangThai = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_khachHang", x => x.maKH);
                    table.ForeignKey(
                        name: "FK_khachHang_account",
                        column: x => x.maAccount,
                        principalTable: "Account",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    MaSP = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSP_Code = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true, computedColumnSql: "('SP'+right('0000'+CONVERT([varchar](4),[MaSP]),(4)))", stored: true),
                    TenSP = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DonGiaKhuyenMai = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    HinhAnh = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    maLoaiDen = table.Column<int>(type: "int", nullable: false),
                    VatLieu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    mauSac = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    kichThuoc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    thuongHieu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    trangThai = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    so_Luong_Ton = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_produc", x => x.MaSP);
                    table.ForeignKey(
                        name: "FK_produc_loaiSanPham",
                        column: x => x.maLoaiDen,
                        principalTable: "LoaiSanPham",
                        principalColumn: "maLoaiSP");
                });

            migrationBuilder.CreateTable(
                name: "GioHang",
                columns: table => new
                {
                    maSP = table.Column<int>(type: "int", nullable: false),
                    maKH = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    soLuong = table.Column<int>(type: "int", nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(18,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GIOHANG", x => new { x.maSP, x.maKH, x.TrangThai });
                    table.ForeignKey(
                        name: "FK_GIOHANG_khachHang",
                        column: x => x.maKH,
                        principalTable: "KhachHang",
                        principalColumn: "maKH");
                    table.ForeignKey(
                        name: "FK_GIOHANG_produc",
                        column: x => x.maSP,
                        principalTable: "Product",
                        principalColumn: "MaSP");
                });

            migrationBuilder.CreateIndex(
                name: "UQ_account_userName",
                table: "Account",
                column: "userName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_id_Code",
                table: "Account",
                column: "id_Code",
                unique: true,
                filter: "[id_Code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GioHang_maKH",
                table: "GioHang",
                column: "maKH");

            migrationBuilder.CreateIndex(
                name: "IX_KhachHang_maAccount",
                table: "KhachHang",
                column: "maAccount");

            migrationBuilder.CreateIndex(
                name: "UQ_khachHang_Email",
                table: "KhachHang",
                column: "email",
                unique: true,
                filter: "[email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_maKH_Code",
                table: "KhachHang",
                column: "maKH_Code",
                unique: true,
                filter: "[maKH_Code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_loaiSanPham_Code",
                table: "LoaiSanPham",
                column: "maLoaiSP_Code",
                unique: true,
                filter: "[maLoaiSP_Code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_loaiSanPham_Ten",
                table: "LoaiSanPham",
                column: "tenLoaiSP",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_maLoaiDen",
                table: "Product",
                column: "maLoaiDen");

            migrationBuilder.CreateIndex(
                name: "UQ_MaSP_Code",
                table: "Product",
                column: "MaSP_Code",
                unique: true,
                filter: "[MaSP_Code] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GioHang");

            migrationBuilder.DropTable(
                name: "KhachHang");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "Account");

            migrationBuilder.DropTable(
                name: "LoaiSanPham");
        }
    }
}
