using AiLaTrieuPhu.DTO;
using AiLaTrieuPhu.BUS.Lifelines; // Cần thiết cho các class trợ giúp
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AiLaTrieuPhu.BUS
{
    public class GameEngine
    {
        // ⚠️ THAY "YourServerName" BẰNG TÊN SERVER SQL CỦA BẠN!
        private readonly string _connectionString = "Data Source=LAPTOP-7R6VB1JS;Initial Catalog=AiLaTrieuPhuDB;Integrated Security=True;";

        public int CurrentLevel { get; private set; } = 0;
        public decimal CurrentPrize { get; private set; } = 0M;

        // SỬA LỖI: Dùng public set để Form1 có thể thay đổi trạng thái khi Walk Away
        public bool IsGameOver { get; set; } = false;

        // ✅ KHAI BÁO CÁC ĐỐI TƯỢNG TRỢ GIÚP
        public FiftyFifty FiftyFifty { get; private set; }
        public PhoneAFriend PhoneAFriend { get; private set; }
        public AskTheAudience AskTheAudience { get; private set; }

        public GameEngine()
        {
            // Khởi tạo các đối tượng trợ giúp
            FiftyFifty = new FiftyFifty();
            PhoneAFriend = new PhoneAFriend();
            AskTheAudience = new AskTheAudience();

            ResetGame();
        }

        public void ResetGame()
        {
            CurrentLevel = 0;
            CurrentPrize = 0M;
            IsGameOver = false;

            // RESET TRẠNG THÁI TRỢ GIÚP
            FiftyFifty.Reset();
            PhoneAFriend.Reset();
            AskTheAudience.Reset();
        }

        /// <summary>
        /// Ánh xạ cấp độ Game (1-15) sang cấp độ SQL (1, 2, 3) theo chu kỳ (Random Grouping).
        /// </summary>
        private int MapGameLevelToSqlCapDo(int gameLevel)
        {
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

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[dbo].[LayCauHoiNgauNhien]", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CapDo", capDoSQL);

                    try
                    {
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
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi kết nối hoặc truy vấn Database: " + ex.Message, "Lỗi Nghiêm Trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        IsGameOver = true;
                        return null;
                    }
                }
            }

            return nextQuestion;
        }

        /// <summary>
        /// Cập nhật tiền thưởng sau khi trả lời đúng cấp độ CurrentLevel.
        /// </summary>
        public void ConfirmCorrectAnswer()
        {
            CurrentPrize = PrizeManager.GetPrizeForLevel(CurrentLevel);
        }
    }
}