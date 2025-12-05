using AiLaTrieuPhu.DAO;
using AiLaTrieuPhu.DTO;
using System.Collections.Generic;

namespace AiLaTrieuPhu.BUS
{
    // Lớp tĩnh quản lý nghiệp vụ HighScore
    public static class HighScoreManager
    {
        private static HighScoreDAO _dao = new HighScoreDAO();

        public static bool AddHighScore(string playerName, long prizeAmount)
        {
            return _dao.AddHighScore(playerName, prizeAmount);
        }

        public static List<HighScore> GetTopHighScores(int topN = 10)
        {
            return _dao.GetTopHighScores(topN);
        }
    }
}