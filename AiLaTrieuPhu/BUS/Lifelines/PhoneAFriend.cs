using AiLaTrieuPhu.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AiLaTrieuPhu.BUS.Lifelines
{
    public class PhoneAFriend : LifelineBase
    {
        public string Execute(CauHoi currentQuestion)
        {
            if (IsUsed) return null;
            MarkAsUsed();

            Random rand = new Random();

            if (rand.Next(1, 11) <= 8) // 80% người thân đưa ra đáp án đúng
            {
                return currentQuestion.DapAnDung;
            }
            else // 20% người thân đưa ra đáp án sai ngẫu nhiên
            {
                string[] allOptions = { "A", "B", "C", "D" };

                // Lọc ra danh sách các đáp án SAI
                List<string> wrongOptions = allOptions
                    .Where(option => option != currentQuestion.DapAnDung)
                    .ToList();

                // Chọn ngẫu nhiên 1 đáp án từ 3 đáp án sai còn lại
                int index = rand.Next(wrongOptions.Count);
                return wrongOptions[index];
            }
        }
    }
}