using AiLaTrieuPhu.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AiLaTrieuPhu.BUS.Lifelines
{
    public class FiftyFifty : LifelineBase
    {
        public List<string> Execute(CauHoi currentQuestion)
        {
            if (IsUsed) return null;
            MarkAsUsed();

            List<string> options = new List<string> { "A", "B", "C", "D" };
            string correctOption = currentQuestion.DapAnDung;

            // Lấy ra 3 đáp án sai
            List<string> wrongOptions = options.Where(o => o != correctOption).ToList();

            // Xáo trộn ngẫu nhiên danh sách 3 đáp án sai và chỉ lấy 2 cái đầu để ẩn
            Random rand = new Random();

            List<string> optionsToHide = wrongOptions
                .OrderBy(x => rand.Next())
                .Take(2)
                .ToList();

            return optionsToHide;
        }
    }
}