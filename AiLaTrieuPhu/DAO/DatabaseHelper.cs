using System;
using System.Data;
using System.Data.SqlClient;
using AiLaTrieuPhu.DTO;
using System.Windows.Forms; // ⚠️ Cần thêm thư viện này để dùng MessageBox

namespace AiLaTrieuPhu.DAO
{
    public class DatabaseHelper
    {
        // Kiểm tra lại tên Server và Database một lần nữa
        private readonly string connectionString = @"Data Source=LAPTOP-7R6VB1JS;Initial Catalog=AiLaTrieuPhuDB;Integrated Security=True";

        public CauHoi GetQuestionByLevel(int capDo)
        {
            CauHoi question = null;

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();

                    // Thử lấy câu hỏi ngẫu nhiên bằng Stored Procedure
                    SqlCommand sqlCommand = new SqlCommand("LayCauHoiNgauNhien", sqlConnection);
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Parameters.AddWithValue("@CapDo", capDo);

                    SqlDataReader dataReader = sqlCommand.ExecuteReader();

                    if (dataReader.Read())
                    {
                        question = new CauHoi();
                        // Đảm bảo tên cột khớp 100% với tên cột trong SQL Server
                        question.ID = (int)dataReader["ID"];
                        question.NoiDung = dataReader["NoiDung"].ToString();
                        question.DapAnA = dataReader["DapAnA"].ToString();
                        question.DapAnB = dataReader["DapAnB"].ToString();
                        question.DapAnC = dataReader["DapAnC"].ToString();
                        question.DapAnD = dataReader["DapAnD"].ToString();
                        question.DapAnDung = dataReader["DapAnDung"].ToString();
                        question.CapDo = (int)dataReader["CapDo"];
                    }
                }
                catch (Exception ex)
                {
                    // 🚨 HIỂN THỊ LỖI KẾT NỐI/SQL RÕ RÀNG HƠN
                    MessageBox.Show("Lỗi kết nối hoặc truy vấn SQL: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // Không ném lỗi, chỉ hiển thị thông báo
                    return null;
                }
            }
            return question;
        }
        // ... (Các hàm khác)
    }
}
