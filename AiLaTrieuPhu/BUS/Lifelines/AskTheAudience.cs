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

            string correct = currentQuestion.DapAnDung;
            Random rand = new Random();

            // 1. Gán tỷ lệ cho đáp án đúng (từ 40% đến 70%)
            int correctPercent = rand.Next(40, 71);
            results[correct] = correctPercent;
            int remainingPercent = 100 - correctPercent;

            // 2. Phân bổ phần trăm còn lại cho các đáp án sai
            List<string> wrongOptions = results.Keys.Where(k => k != correct).ToList();
            wrongOptions = wrongOptions.OrderBy(x => rand.Next()).ToList(); // Xáo trộn

            int w1 = 0;
            int w2 = 0;
            int w3 = 0;

            if (remainingPercent > 0)
            {
                w1 = rand.Next(0, remainingPercent + 1);
                int tempRemaining = remainingPercent - w1;

                if (tempRemaining > 0)
                {
                    w2 = rand.Next(0, tempRemaining + 1);
                    w3 = tempRemaining - w2;
                }
                else
                {
                    w2 = w3 = 0;
                }
            }

            results[wrongOptions[0]] = w1;
            results[wrongOptions[1]] = w2;
            results[wrongOptions[2]] = w3;

            return results;
        }
    }
}