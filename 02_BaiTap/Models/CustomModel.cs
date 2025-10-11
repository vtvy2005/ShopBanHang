using System.Data;
using Microsoft.Data.SqlClient;

namespace _02_BaiTap.Models
{
    public class CustomModel
    {


        private readonly DbHelper _dbHelper;

        public CustomModel(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<Custom?> ctkh (int mkh) // lấy khach hang theo ma kh
        {
            Custom? custom = null;
            using (var conn = _dbHelper.KetNoi())
            {
                await conn.OpenAsync();
                string sql = @" select   * from  khachHang  where  maKH = @MaKH";
                 
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", mkh);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {

                            custom = new Custom
                            {
                                maKH = reader.GetInt32(0),
                                maKH_Code = reader["maKH_Code"].ToString(),
                                maAccount = reader.GetInt32(0),
                                tenKH = reader["tenKH"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                email = reader["email"].ToString(),
                                address = reader["address"].ToString(),
                                feedback = reader["feedback"].ToString(),


                            };

                        }
                    }
                }

            }

            return custom;
        }

    }
}
