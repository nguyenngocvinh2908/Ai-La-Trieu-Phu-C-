using System;

namespace AiLaTrieuPhu.DTO
{
    public class CauHoi
    {
        public int ID { get; set; }
        public string NoiDung { get; set; }
        public string DapAnA { get; set; }
        public string DapAnB { get; set; }
        public string DapAnC { get; set; }
        public string DapAnD { get; set; }
        public string DapAnDung { get; set; } // Chỉ chứa 'A', 'B', 'C', hoặc 'D'
        public int CapDo { get; set; }
    }
}