using AiLaTrieuPhu.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AiLaTrieuPhu.DAO
{
    public class HighScoreDAO
    {
        // ✅ 1. CHUỖI KẾT NỐI: Giữ nguyên tên Server đã kết nối SSMS thành công.
        private const string ConnectionString = "Data Source=LAPTOP-7R6VB1JS;Initial Catalog=AiLaTrieuPhuDB;Integrated Security=True";

        /// <summary>
                /// Thêm điểm/tiền thưởng mới vào database.
                /// </summary>
        public bool AddHighScore(string playerName, long prizeAmount)
        {
            // ✅ 2. SỬA TÊN BẢNG: Đổi từ NguoiChoi thành dbo.NguoiChoi
            string query = "INSERT INTO dbo.NguoiChoi (TenNguoiChoi, TienThuong, NgayChoi) VALUES (@name, @prize, @time)";

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", playerName);
                    command.Parameters.Add("@prize", SqlDbType.Decimal).Value = (decimal)prizeAmount;
                    command.Parameters.AddWithValue("@time", DateTime.Now);

                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm điểm vào database: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Lấy danh sách điểm cao nhất.
        /// </summary>
        public List<HighScore> GetTopHighScores(int topN = 10)
        {
            List<HighScore> list = new List<HighScore>();
            // ✅ 3. SỬA TÊN BẢNG: Đổi từ HighScores thành dbo.NguoiChoi
            string query = $"SELECT TOP {topN} ID, TenNguoiChoi, TienThuong, NgayChoi FROM dbo.NguoiChoi ORDER BY TienThuong DESC, NgayChoi ASC";

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new HighScore
                            {
                                ID = reader.GetInt32(0),
                                TenNguoiChoi = reader.GetString(1),
                                TienThuong = reader.GetDecimal(2),
                                NgayChoi = reader.GetDateTime(3)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải điểm cao từ database: " + ex.Message, "Lỗi Tải Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return list;
        }
    }
}