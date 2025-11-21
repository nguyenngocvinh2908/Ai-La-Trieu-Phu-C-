using System.Collections.Generic;

namespace AiLaTrieuPhu.BUS
{
    public static class PrizeManager
    {
        private static readonly Dictionary<int, decimal> _prizeMap = new Dictionary<int, decimal>()
        {
            // Level: Prize (Tiền thưởng đạt được khi trả lời đúng câu này)
            { 1, 200000M },
            { 2, 400000M },
            { 3, 600000M },
            { 4, 1000000M },
            { 5, 2000000M },    // Mốc An toàn 1
            { 6, 3000000M },
            { 7, 6000000M },
            { 8, 10000000M },
            { 9, 14000000M },
            { 10, 22000000M },  // Mốc An toàn 2
            { 11, 30000000M },
            { 12, 45000000M },
            { 13, 65000000M },
            { 14, 100000000M },
            { 15, 150000000M }  // Mốc Chiến Thắng Tuyệt Đối
        };

        public static decimal GetPrizeForLevel(int level)
        {
            if (level >= 1 && level <= 15 && _prizeMap.ContainsKey(level))
            {
                return _prizeMap[level];
            }
            return 0M;
        }

        /// <summary>
        /// Lấy số tiền người chơi mang về khi thua hoặc dừng cuộc chơi (dựa trên mốc an toàn).
        /// </summary>
        /// <param name="lastCorrectLevel">Cấp độ CAO NHẤT đã trả lời đúng (CurrentLevel - 1).</param>
        public static decimal GetFinalPrize(int lastCorrectLevel)
        {
            if (lastCorrectLevel >= 15)
                return _prizeMap[15];

            if (lastCorrectLevel >= 10)
                return _prizeMap[10]; // Vượt mốc 10

            if (lastCorrectLevel >= 5)
                return _prizeMap[5]; // Vượt mốc 5

            return 0M; // Thua trước mốc 5
        }
    }
}