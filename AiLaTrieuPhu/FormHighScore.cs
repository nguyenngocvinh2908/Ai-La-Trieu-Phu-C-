using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AiLaTrieuPhu.BUS;
using AiLaTrieuPhu.DTO;

namespace AiLaTrieuPhu
{
    public partial class FormHighScore : Form
    {
        public FormHighScore()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            LoadHighScores();
        }

        private void LoadHighScores()
        {
            try
            {
                List<HighScore> scores = HighScoreManager.GetTopHighScores(10);

                // =============================================================
                // ✅ LOGIC XỬ LÝ KHI KHÔNG CÓ DỮ LIỆU
                // =============================================================
                if (scores == null || scores.Count == 0)
                {
                    // ⚠️ Đảm bảo bạn đã thêm một Label có tên 'lblNoData' vào Form này.
                    if (lblNoData != null)
                    {
                        dgvHighScores.Visible = false; // Ẩn DataGridView
                        lblNoData.Text = "🤩 BẢNG XẾP HẠNG TRỐNG! Hãy là người chơi đầu tiên ghi danh!";
                        lblNoData.Visible = true; // Hiển thị thông báo
                        return; // Ngừng thực thi nếu không có dữ liệu
                    }
                }
                // Nếu có dữ liệu, đảm bảo Label ẩn đi
                if (lblNoData != null)
                {
                    lblNoData.Visible = false;
                }
                // =============================================================

                // ⚠️ Kiểm tra: Đảm bảo DataGridView tên là dgvHighScores
                if (dgvHighScores != null)
                {
                    dgvHighScores.Visible = true; // Hiện DataGridView
                    // Gán List<T> làm DataSource
                    dgvHighScores.DataSource = scores;

                    // Thiết lập tên cột (Tùy chọn)
                    if (dgvHighScores.Columns["TenNguoiChoi"] != null)
                        dgvHighScores.Columns["TenNguoiChoi"].HeaderText = "Tên Người Chơi";

                    if (dgvHighScores.Columns["TienThuong"] != null)
                        dgvHighScores.Columns["TienThuong"].HeaderText = "Tiền Thưởng (VNĐ)";

                    if (dgvHighScores.Columns["NgayChoi"] != null)
                        dgvHighScores.Columns["NgayChoi"].HeaderText = "Ngày Chơi";

                    // Ẩn cột ID không cần thiết
                    if (dgvHighScores.Columns["ID"] != null)
                        dgvHighScores.Columns["ID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải bảng điểm: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormHighScore_Load(object sender, EventArgs e)
        {
        }
    }
}