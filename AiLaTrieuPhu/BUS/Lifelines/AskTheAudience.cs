using AiLaTrieuPhu.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AiLaTrieuPhu.BUS.Lifelines
{
    public class AskTheAudience : LifelineBase
    {
        public Dictionary<string, int> Execute(CauHoi currentQuestion)
        {
            if (IsUsed) return null;
            MarkAsUsed();

            Dictionary<string, int> results = new Dictionary<string, int>
            {
                {"A", 0}, {"B", 0}, {"C", 0}, {"D", 0}
            };

            // Logic đơn giản: Đáp án đúng được ưu tiên tỷ lệ cao
            string correct = currentQuestion.DapAnDung;
            Random rand = new Random();
            int totalPercent = 100;

            // Gán tỷ lệ cho đáp án đúng (ví dụ: 40-70% tùy độ khó)
            int correctPercent = rand.Next(40, 71);
            results[correct] = correctPercent;
            totalPercent -= correctPercent;

            // Phân bổ phần trăm còn lại cho các đáp án sai
            List<string> wrongOptions = results.Keys.Where(k => k != correct).ToList();

            int remaining = totalPercent;
            for (int i = 0; i < wrongOptions.Count; i++)
            {
                string option = wrongOptions[i];
                if (i == wrongOptions.Count - 1)
                {
                    results[option] = remaining; // Gán phần còn lại cho đáp án cuối cùng
                }
                else
                {
                    int share = rand.Next(0, remaining + 1);
                    results[option] = share;
                    remaining -= share;
                }
            }

            return results; // Trả về tỷ lệ bình chọn theo đáp án
        }
    }
}