using AiLaTrieuPhu.DTO;
using AiLaTrieuPhu.BUS.Lifelines;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data;

namespace AiLaTrieuPhu.BUS
{
    public class GameEngine
    {
        // ⚠️ THAY "LAPTOP-7R6VB1JS" BẰNG TÊN SERVER SQL CỦA BẠN!
        private readonly string _connectionString = "Data Source=LAPTOP-7R6VB1JS;Initial Catalog=AiLaTrieuPhuDB;Integrated Security=True;";

        public int CurrentLevel { get; private set; } = 0;
        public decimal CurrentPrize { get; private set; } = 0M;

        public bool IsGameOver { get; set; } = false;

        // Trợ giúp
        public FiftyFifty FiftyFifty { get; private set; } = new FiftyFifty();
        public PhoneAFriend PhoneAFriend { get; private set; } = new PhoneAFriend();
        public AskTheAudience AskTheAudience { get; private set; } = new AskTheAudience();

        public GameEngine()
        {
            ResetGame();
        }

        public void ResetGame()
        {
            CurrentLevel = 0;
            CurrentPrize = 0M;
            IsGameOver = false;

            FiftyFifty.Reset();
            PhoneAFriend.Reset();
            AskTheAudience.Reset();
        }

        // Ánh xạ cấp độ Game (1-15) sang cấp độ SQL (1, 2, 3) để lấy câu hỏi
        private int MapGameLevelToSqlCapDo(int gameLevel)
        {
            // Cấp độ 1, 4, 7, 10, 13 -> CapDo 1 (Dễ)
            // Cấp độ 2, 5, 8, 11, 14 -> CapDo 2 (Trung bình)
            // Cấp độ 3, 6, 9, 12, 15 -> CapDo 3 (Khó)
            return (gameLevel - 1) % 3 + 1;
        }

        public CauHoi LoadNextQuestion()
        {
            CurrentLevel++;

            if (CurrentLevel > 15)
            {
                IsGameOver = true;
                return null; // Thắng tuyệt đối
            }

            int capDoSQL = MapGameLevelToSqlCapDo(CurrentLevel);
            CauHoi nextQuestion = null;

            // Đã thêm khối try-catch để bắt lỗi Database, ngăn chương trình crash ngầm
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("[dbo].[LayCauHoiNgauNhien]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CapDo", capDoSQL);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        nextQuestion = new CauHoi
                        {
                            ID = reader.GetInt32(reader.GetOrdinal("ID")),
                            NoiDung = reader.GetString(reader.GetOrdinal("NoiDung")),
                            DapAnA = reader.GetString(reader.GetOrdinal("DapAnA")),
                            DapAnB = reader.GetString(reader.GetOrdinal("DapAnB")),
                            DapAnC = reader.GetString(reader.GetOrdinal("DapAnC")),
                            DapAnD = reader.GetString(reader.GetOrdinal("DapAnD")),
                            DapAnDung = reader.GetString(reader.GetOrdinal("DapAnDung")),
                            CapDo = reader.GetInt32(reader.GetOrdinal("CapDo"))
                        };
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                // Báo lỗi rõ ràng và thiết lập IsGameOver = true để Form1 đóng lại
                MessageBox.Show("Lỗi Database khi tải câu hỏi. Vui lòng kiểm tra chuỗi kết nối và Stored Procedure. Chi tiết: " + ex.Message, "Lỗi Nghiêm Trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                IsGameOver = true;
                return null;
            }

            return nextQuestion;
        }

        public void ConfirmCorrectAnswer()
        {
            // Lấy tiền thưởng của câu vừa hoàn thành (CurrentLevel đã tăng lên 1)
            CurrentPrize = PrizeManager.GetPrizeForLevel(CurrentLevel);
        }

        // Cần thêm các phương thức/logic cho Lifeline (FiftyFifty, PhoneAFriend, AskTheAudience) nếu chưa có
        // Tuy nhiên, logic này thường nằm trong các lớp Lifeline riêng biệt (như using AiLaTrieuPhu.BUS.Lifelines;)
    }
}