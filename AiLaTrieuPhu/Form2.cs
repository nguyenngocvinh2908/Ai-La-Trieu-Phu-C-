using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic; // 💡 ĐÃ THÊM: Để sử dụng InputBox
using AiLaTrieuPhu; // Đảm bảo namespace này chứa FormHighScore

namespace AiLaTrieuPhu
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            // 1. Nhập tên
            string playerName = Interaction.InputBox("Vui lòng nhập tên người chơi:", "Bắt Đầu Game", "Người chơi 1");

            if (string.IsNullOrWhiteSpace(playerName)) return;

            try
            {
                this.Hide(); // Ẩn Menu

                // 2. Cố gắng khởi tạo Form1
                // Nếu lỗi xảy ra ở đây (do GameEngine hoặc Database), nó sẽ nhảy xuống catch
                Form1 gameForm = new Form1(playerName);

                // 3. Hiển thị Form Game
                gameForm.ShowDialog();
            }
            catch (Exception ex)
            {
                // ⚠️ ĐÂY LÀ CHÌA KHÓA: Hiển thị lỗi ra màn hình thay vì im lặng
                MessageBox.Show("Không thể khởi động game. Lỗi chi tiết:\n" + ex.Message + "\n\n" + ex.StackTrace,
                                "Lỗi Khởi Động", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Dù có lỗi hay không, luôn hiện lại Menu để không bị mất chương trình
                this.Show();
            }
        }

        private void btnHighScore_Click(object sender, EventArgs e)
        {
            // Kiểm tra và sử dụng FormHighScore (đã giả định nằm trong cùng namespace)
            FormHighScore highScoreForm = new FormHighScore();
            highScoreForm.ShowDialog();
        }

        // Trong Form2.cs
        private void btnExit_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại xác nhận trước khi thoát
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi trò chơi không?", "Xác Nhận Thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Lệnh này đóng toàn bộ ứng dụng
                Application.Exit();

                // Hoặc có thể dùng lệnh này nếu bạn chỉ muốn đóng Form hiện tại:
                // this.Close(); 
            }
        }

        // Phương thức từ Designer (KHÔNG XÓA)
        private void Form2_Load(object sender, EventArgs e)
        {
        }
    }
}