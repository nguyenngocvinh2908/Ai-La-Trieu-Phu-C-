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

            // Logic 50:50: Chọn ngẫu nhiên 2 đáp án sai để ẩn
            List<string> options = new List<string> { "A", "B", "C", "D" };
            string correctOption = currentQuestion.DapAnDung;

            // Lấy ra các đáp án sai
            List<string> wrongOptions = options.Where(o => o != correctOption).ToList();

            // Chọn ngẫu nhiên 2 đáp án sai để ẩn
            Random rand = new Random();
            List<string> optionsToHide = new List<string>();

            for (int i = 0; i < 2; i++)
            {
                int index = rand.Next(wrongOptions.Count);
                optionsToHide.Add(wrongOptions[index]);
                wrongOptions.RemoveAt(index);
            }

            return optionsToHide; // Trả về danh sách các đáp án (ví dụ: ["A", "C"]) cần ẩn đi.
        }
    }
}