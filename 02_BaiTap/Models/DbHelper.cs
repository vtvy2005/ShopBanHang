//Thanh Vỹ - Helper kết nối cơ sở dữ liệu - 8/10/2025
using System.Data;
using Microsoft.Data.SqlClient;

namespace _02_BaiTap.Models
{
    public class DbHelper
    {
        private readonly string? _chuoiKetNoi;

        public DbHelper(IConfiguration config)
        {
            _chuoiKetNoi = config.GetConnectionString("dbShopLight");
        }

        public SqlConnection KetNoi()
        {
            return new SqlConnection(_chuoiKetNoi);
        }
    }
}

