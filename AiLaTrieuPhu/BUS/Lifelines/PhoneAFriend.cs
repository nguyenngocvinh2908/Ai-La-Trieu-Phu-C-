using AiLaTrieuPhu.DTO;
using System;

namespace AiLaTrieuPhu.BUS.Lifelines
{
    public class PhoneAFriend : LifelineBase
    {
        public string Execute(CauHoi currentQuestion)
        {
            if (IsUsed) return null;
            MarkAsUsed();

            // Tạm thời trả về đáp án đúng 80% thời gian, 20% trả về đáp án sai ngẫu nhiên
            Random rand = new Random();
            if (rand.Next(1, 11) <= 8) // 80% đúng
            {
                return currentQuestion.DapAnDung;
            }
            else // 20% sai
            {
                string[] options = { "A", "B", "C", "D" };
                string wrongAnswer;
                do
                {
                    wrongAnswer = options[rand.Next(options.Length)];
                } while (wrongAnswer == currentQuestion.DapAnDung);
                return wrongAnswer;
            }
        }
    }
}