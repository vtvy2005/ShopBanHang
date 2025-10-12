using System.Data;
using Microsoft.Data.SqlClient;

namespace _02_BaiTap.Models
{
    public class ProductModel
    {
        private readonly DbHelper _dbHelper;

        public ProductModel(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<Product> dssp()// lấy tất cả sản phẩm
        {
            var list = new List<Product>();

            using (SqlConnection conn = _dbHelper.KetNoi())
            {
                string sql = @"select p.*, l.tenLoaiSP from produc p join loaiSanPham l on p.maLoaiDen = l.maLoaiSP where p.trangThai = 1";

                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Product
                        {
                            MaSP = reader.GetInt32(0),
                            MaSP_Code = reader["MaSP_Code"].ToString(),
                            TenSP = reader["TenSP"].ToString(),
                            DonGia = reader["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["DonGia"]),
                            DonGiaKhuyenMai = reader["DonGiaKhuyenMai"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["DonGiaKhuyenMai"]),
                            HinhAnh = reader["HinhAnh"].ToString(),
                            MoTa = reader["MoTa"].ToString(),
                            mauSac = reader["mauSac"].ToString(),
                            maLoaiDen = Convert.ToInt32(reader["maLoaiDen"]),
                            tenLoaiSP = reader["tenLoaiSP"].ToString(),
                            kichThuoc = reader["kichThuoc"].ToString(),
                            thuongHieu = reader["thuongHieu"].ToString(),
                            so_Luong_Ton = Convert.ToInt32(reader["so_Luong_Ton"])
                        });
                    }
                }
            }
            return list;
        }
        public  Product? spTheoId(string id)//lấy từng sản phẩm dựa vào id
        {
            Product? product = null;
            using (var conn = _dbHelper.KetNoi())
            {
                conn.Open();
                string sql = @"select p.*, l.tenLoaiSP
                               from produc p join loaiSanPham l on p.maLoaiDen = l.maLoaiSP where p.MaSP_Code = @MaSP_Code";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSP_Code", id);
                    using (var reader =  cmd.ExecuteReader())
                    {
                        if ( reader.Read())
                        {
                            product = new Product
                            {
                                MaSP = reader.GetInt32(0),
                                MaSP_Code = reader["MaSP_Code"].ToString(),
                                TenSP = reader["TenSP"].ToString(),
                                DonGia = reader["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["DonGia"]),
                                DonGiaKhuyenMai = reader["DonGiaKhuyenMai"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["DonGiaKhuyenMai"]),
                                HinhAnh = reader["HinhAnh"].ToString(),
                                MoTa = reader["MoTa"].ToString(),
                                maLoaiDen = Convert.ToInt32(reader["maLoaiDen"]),
                                tenLoaiSP = reader["tenLoaiSP"].ToString(),
                                mauSac = reader["mauSac"].ToString(),
                                kichThuoc = reader["kichThuoc"].ToString(),
                                thuongHieu = reader["thuongHieu"].ToString(),
                                so_Luong_Ton = Convert.ToInt32(reader["so_Luong_Ton"])
                            };
                        }
                    }
                }
            }
            return product;
        }
    }
}
