using System.Data;
using Microsoft.Data.SqlClient;

namespace _02_BaiTap.Models
{
    public class CartModel 
    {
        private readonly DbHelper _dbHelper;

        public CartModel(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<CartCustom?> dsgh(int mkh) // lấy ds gio hang theo ma kh
        {
            var list = new List<CartCustom>();

            using (var conn = _dbHelper.KetNoi())
            {
                conn.Open();
                string sql = @"select   kh.tenKH ,p.TenSP ,p.HinhAnh,p.DonGia,p.DonGiaKhuyenMai,p.kichThuoc,p.maLoaiDen,p.thuongHieu, gh.soLuong,gh.TongTien,gh.TrangThai 
                                        from produc p join GIOHANG gh on p.MaSP= gh.maSP join khachHang kh on kh.maKH= gh.maKH
                                        where kh.maKH = 201 and gh.TrangThai=1";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", mkh);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            list.Add(new CartCustom
                            {


                                tenKH = reader["tenKH"].ToString(),
                                TenSP = reader["TenSP"].ToString(),
                                HinhAnh = reader["HinhAnh"].ToString(),
                                DonGia = reader["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["DonGia"]),
                                DonGiaKhuyenMai = reader["DonGiaKhuyenMai"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["DonGiaKhuyenMai"]),
                                kichThuoc = reader["kichThuoc"].ToString(),
                                maLoaiDen = Convert.ToInt32(reader["maLoaiDen"]),
                                thuongHieu = reader["thuongHieu"].ToString(),

                                soLuong = Convert.ToInt32(reader["soLuong"]),
                                TongTien = reader["TongTien"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TongTien"]),

                                TrangThai = reader["TrangThai"] != DBNull.Value && Convert.ToBoolean(reader["TrangThai"])

                            });

                        }
                    }
                }

            }

            return list;
        }


        public bool addToCart(Cart cart)
        {
            Console.WriteLine("Thêm vào giỏ hàng");
            try
            {
                using (var conn = _dbHelper.KetNoi())
                {
                    conn.Open();
                    string check = @"SELECT SoLuong FROM GioHang 
                                    WHERE MaSP = @masp AND MaKH = @makh";
                    using (SqlCommand checkCmd = new SqlCommand(check, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@masp", cart.maSP);
                        checkCmd.Parameters.AddWithValue("@makh", cart.maKH);
                        var existingQty = checkCmd.ExecuteScalar();
                        if (existingQty != null)
                        {
                            string updateQuery = @"UPDATE GioHang 
                                                SET SoLuong = SoLuong + @soluong, TongTien = TongTien + @tongtien 
                                                WHERE MaSP = @masp AND MaKH = @makh";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@soluong", cart.soLuong);
                                updateCmd.Parameters.AddWithValue("@tongtien", cart.TongTien);
                                updateCmd.Parameters.AddWithValue("@masp", cart.maSP);
                                updateCmd.Parameters.AddWithValue("@makh", cart.maKH);
                                updateCmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string insert = "Insert into GioHang (MaSP, MaKH, SoLuong, TongTien, TrangThai) " +
                            "Values (@masp, @makh, @soluong, @tongtien, 1)";
                            using (SqlCommand com = new SqlCommand(insert, conn))
                            {
                                com.Parameters.AddWithValue("@masp", cart.maSP);
                                com.Parameters.AddWithValue("@makh", cart.maKH);
                                com.Parameters.AddWithValue("@soluong", cart.soLuong);
                                com.Parameters.AddWithValue("@tongtien", cart.TongTien);

                                com.ExecuteNonQuery();
                            }
                        }
                    }
                }
                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Thêm thất bại" + ex.Message);
                return false;
            }
        }

        public bool removeFromCart(Cart cart)
        {
            try
            {
                using (var conn = _dbHelper.KetNoi())
                {
                    conn.Open();
                    string insert = " UPDATE GioHang SET TrangThai = 0 WHERE maSP = @masp AND maKH = @makh ";
                    using (SqlCommand com = new SqlCommand(insert, conn))
                    {
                        com.Parameters.AddWithValue("@masp", cart.maSP);
                        com.Parameters.AddWithValue("@makh", cart.maKH);

                        com.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Xóa thất bại " + ex.Message);
                return false;
            }
        }
    }
}
