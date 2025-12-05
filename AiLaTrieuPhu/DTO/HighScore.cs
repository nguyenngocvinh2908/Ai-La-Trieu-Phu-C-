using System;

namespace AiLaTrieuPhu.DTO
{
    public class HighScore
    {
        public int ID { get; set; }
        public string TenNguoiChoi { get; set; }
        public decimal TienThuong { get; set; }
        public DateTime NgayChoi { get; set; }
    }
}