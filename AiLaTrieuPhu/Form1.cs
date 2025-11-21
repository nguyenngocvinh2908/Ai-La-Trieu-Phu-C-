using AiLaTrieuPhu.BUS;
using AiLaTrieuPhu.DTO;
using System;
using System.Collections.Generic;
using System.Drawing; // Đảm bảo dòng này tồn tại
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiLaTrieuPhu
{
    public partial class Form1 : Form
    {
        private GameEngine _gameEngine;
        private CauHoi _currentQuestion;

        private Button[] _answerButtons;
        private PictureBox[] _lifelineIcons;
        private Label[] _prizeLabels;

        public Form1()
        {
            InitializeComponent();
            _gameEngine = new GameEngine();

            _answerButtons = new Button[] { btnA, btnB, btnC, btnD };
            _lifelineIcons = new PictureBox[] { pbFiftyFifty, pbPhoneAFriend, pbAskTheAudience };

            // Gắn sự kiện Click cho các nút đáp án
            foreach (var btn in _answerButtons)
            {
                btn.Click += AnswerButton_Click;
            }

            // Gắn sự kiện click cho nút Dừng cuộc chơi
            this.btnWalkAway.Click += btnWalkAway_Click;

            // Gắn sự kiện click cho các trợ giúp
            pbFiftyFifty.Click += pbFiftyFifty_Click;
            pbPhoneAFriend.Click += pbPhoneAFriend_Click;
            pbAskTheAudience.Click += pbAskTheAudience_Click;

            // Gắn sự kiện Resize để căn giữa lại giao diện
            this.Resize += Form1_Resize;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CenterMainGameArea(); // Căn giữa giao diện khi Form Load
            InitializePrizeBoard();
            LoadQuestion();
        }

        #region Xử lý Căn giữa Giao diện
        private void CenterMainGameArea()
        {
            // Lấy kích thước Form hiện tại
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

            // Lấy kích thước Panel chính
            int panelWidth = pnlMainGameArea.Width;
            int panelHeight = pnlMainGameArea.Height;

            // Căn giữa
            pnlMainGameArea.Left = (formWidth - panelWidth) / 2;
            pnlMainGameArea.Top = (formHeight - panelHeight) / 2;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            // Căn giữa lại khi thay đổi kích thước Form
            CenterMainGameArea();
        }
        #endregion

        #region Xử lý Hiển thị Tiền Thưởng

        // Phương thức để định dạng và hiển thị số tiền
        public void UpdateCurrentWinnings(long amount)
        {
            // Định dạng số tiền có dấu phẩy phân cách hàng nghìn
            string formattedAmount = amount.ToString("N0", new System.Globalization.CultureInfo("vi-VN"));

            // Cập nhật text của Label
            lblCurrentWinnings.Text = $"Tiền Thưởng Hiện Tại: {formattedAmount} VNĐ";
        }
        #endregion

        private void LoadQuestion()
        {
            _currentQuestion = _gameEngine.LoadNextQuestion();

            if (_currentQuestion == null)
            {
                // Xử lý thắng 15 câu
                decimal finalPrize = PrizeManager.GetPrizeForLevel(15);

                // Cập nhật số tiền cuối cùng (150.000.000 VNĐ)
                UpdateCurrentWinnings((long)finalPrize);

                MessageBox.Show($"CHÚC MỪNG! Bạn đã thắng tuyệt đối và mang về: {finalPrize:N0} VNĐ!", "Chiến Thắng!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _gameEngine.ResetGame();
                UpdatePrizeDisplay();
                UpdateLifelinesDisplay();
                // Khi LoadQuestion được gọi lại sau Reset, tiền thưởng sẽ là 0
                return;
            }

            this.Text = $"Ai Là Triệu Phú - Câu: {_gameEngine.CurrentLevel}";
            lblQuestion.Text = $"Câu {_gameEngine.CurrentLevel}: {_currentQuestion.NoiDung}";

            btnA.Text = $"A. {_currentQuestion.DapAnA}";
            btnB.Text = $"B. {_currentQuestion.DapAnB}";
            btnC.Text = $"C. {_currentQuestion.DapAnC}";
            btnD.Text = $"D. {_currentQuestion.DapAnD}";

            foreach (var btn in _answerButtons)
            {
                btn.Visible = true;
                btn.BackColor = System.Drawing.Color.FromArgb(50, 70, 120); // Màu nút mặc định
                btn.Enabled = true;
            }

            // CẬP NHẬT TIỀN THƯỞNG KHI LOAD CÂU HỎI
            UpdateCurrentWinnings((long)_gameEngine.CurrentPrize);

            UpdatePrizeDisplay();
            UpdateLifelinesDisplay();
        }

        #region Xử lý Đáp án và Kết thúc Game

        private async void AnswerButton_Click(object sender, EventArgs e)
        {
            if (_currentQuestion == null || _gameEngine.IsGameOver) return;

            foreach (var btn in _answerButtons) btn.Enabled = false;

            System.Windows.Forms.Button selectedButton = sender as System.Windows.Forms.Button;
            string selectedOption = selectedButton.Name.Substring(selectedButton.Name.Length - 1);
            string correctOption = _currentQuestion.DapAnDung;

            selectedButton.BackColor = System.Drawing.Color.Yellow;
            await Task.Delay(1500);

            bool isCorrect = (selectedOption == correctOption);

            if (isCorrect)
            {
                selectedButton.BackColor = System.Drawing.Color.LimeGreen;
                _gameEngine.ConfirmCorrectAnswer();

                decimal currentPrize = _gameEngine.CurrentPrize;

                // CẬP NHẬT TIỀN THƯỞNG KHI TRẢ LỜI ĐÚNG
                UpdateCurrentWinnings((long)currentPrize);

                System.Windows.Forms.MessageBox.Show($"Chính xác! Bạn đang có cơ hội nhận: {currentPrize:N0} VNĐ. Chuyển sang Câu {_gameEngine.CurrentLevel + 1}.", "Kết quả", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);

                await Task.Delay(2000);
                LoadQuestion();
            }
            else
            {
                selectedButton.BackColor = System.Drawing.Color.Red;

                foreach (var btn in _answerButtons)
                {
                    if (btn.Name.EndsWith(correctOption))
                    {
                        btn.BackColor = System.Drawing.Color.LimeGreen;
                        break;
                    }
                }

                await Task.Delay(2000);

                decimal finalPrize = PrizeManager.GetFinalPrize(_gameEngine.CurrentLevel - 1);

                // CẬP NHẬT TIỀN THƯỞNG CUỐI CÙNG LÀ MỐC AN TOÀN TRƯỚC KHI RESET
                UpdateCurrentWinnings((long)finalPrize);

                System.Windows.Forms.MessageBox.Show($"Rất tiếc, bạn đã trả lời sai. Đáp án đúng là {correctOption}. Số tiền bạn mang về là: {finalPrize:N0} VNĐ.", "Thua cuộc", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);

                _gameEngine.ResetGame();
                await Task.Delay(1000);
                LoadQuestion();
            }
        }

        private async void btnWalkAway_Click(object sender, EventArgs e)
        {
            if (_currentQuestion == null || _gameEngine.IsGameOver) return;

            decimal walkingPrize = PrizeManager.GetFinalPrize(_gameEngine.CurrentLevel - 1);

            System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
                $"Bạn có chắc muốn dừng cuộc chơi không? Số tiền bạn mang về là: {walkingPrize:N0} VNĐ.",
                "Xác nhận Dừng",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                _gameEngine.IsGameOver = true;

                // CẬP NHẬT TIỀN THƯỞNG CUỐI CÙNG TRƯỚC KHI RESET
                UpdateCurrentWinnings((long)walkingPrize);

                System.Windows.Forms.MessageBox.Show($"Bạn đã dừng cuộc chơi. Chúc mừng, bạn mang về: {walkingPrize:N0} VNĐ.",
                                 "Kết thúc", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);

                await System.Threading.Tasks.Task.Delay(2000); // Đợi 2 giây trước khi reset
                _gameEngine.ResetGame();
                LoadQuestion();
            }
        }

        #endregion

        #region Xử lý Bảng Tiền Thưởng (Vẫn giữ logic cũ)

        private void InitializePrizeBoard()
        {
            _prizeLabels = new System.Windows.Forms.Label[15];
            int labelHeight = pnlPrizeBoard.Height / 15;
            int labelWidth = pnlPrizeBoard.Width;

            for (int i = 0; i < 15; i++)
            {
                int level = 15 - i;
                decimal prize = PrizeManager.GetPrizeForLevel(level);

                System.Windows.Forms.Label lbl = new System.Windows.Forms.Label();
                lbl.Name = $"lblPrize_{level}";
                lbl.Text = $"{level:00}. {prize:N0} VNĐ";

                lbl.AutoSize = false;
                lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                lbl.Height = labelHeight;
                lbl.Width = labelWidth;
                lbl.Top = i * labelHeight;
                lbl.Left = 0;

                lbl.ForeColor = System.Drawing.Color.White;
                lbl.BackColor = System.Drawing.Color.Transparent;

                if (level == 5 || level == 10 || level == 15)
                {
                    lbl.ForeColor = System.Drawing.Color.Yellow;
                    lbl.Font = new System.Drawing.Font(lbl.Font, System.Drawing.FontStyle.Bold);
                }

                _prizeLabels[i] = lbl;
                pnlPrizeBoard.Controls.Add(lbl);
            }
        }

        private void UpdatePrizeDisplay()
        {
            int currentLevel = _gameEngine.CurrentLevel;

            for (int i = 0; i < 15; i++)
            {
                System.Windows.Forms.Label lbl = _prizeLabels[i];
                int level = 15 - i;

                lbl.BackColor = System.Drawing.Color.Transparent;
                lbl.ForeColor = (level == 5 || level == 10 || level == 15) ? System.Drawing.Color.Yellow : System.Drawing.Color.White;
                lbl.Font = (level == 5 || level == 10 || level == 15) ? new System.Drawing.Font(lbl.Font.FontFamily, lbl.Font.Size, System.Drawing.FontStyle.Bold) : new System.Drawing.Font(lbl.Font.FontFamily, lbl.Font.Size, System.Drawing.FontStyle.Regular);

                if (level == currentLevel)
                {
                    lbl.BackColor = System.Drawing.Color.OrangeRed;
                    lbl.ForeColor = System.Drawing.Color.Black;
                    lbl.Font = new System.Drawing.Font(lbl.Font.FontFamily, lbl.Font.Size, System.Drawing.FontStyle.Bold);
                }
                else if (level < currentLevel)
                {
                    lbl.ForeColor = System.Drawing.Color.LightGreen;
                }
            }
        }

        #endregion

        #region Xử lý Sự kiện Trợ giúp (Fix lỗi thông báo khi click lại)

        private void UpdateLifelinesDisplay()
        {
            // Thiết lập trạng thái cho Fifty Fifty
            if (_gameEngine.FiftyFifty.IsUsed)
            {
                pbFiftyFifty.Image = null;
                pbFiftyFifty.BackColor = System.Drawing.Color.Gray;
                pbFiftyFifty.Enabled = true; // Giữ Enabled = true để cho phép click lần 2
            }
            else
            {
                // Tải icon gốc ở đây (nếu có)
                // pbFiftyFifty.Image = Image.FromFile("path/to/icon_5050.png"); 
                pbFiftyFifty.BackColor = System.Drawing.Color.Transparent;
                pbFiftyFifty.Enabled = true;
            }

            // Thiết lập trạng thái cho Phone A Friend
            if (_gameEngine.PhoneAFriend.IsUsed)
            {
                pbPhoneAFriend.Image = null;
                pbPhoneAFriend.BackColor = System.Drawing.Color.Gray;
                pbPhoneAFriend.Enabled = true;
            }
            else
            {
                pbPhoneAFriend.BackColor = System.Drawing.Color.Transparent;
                pbPhoneAFriend.Enabled = true;
            }

            // Thiết lập trạng thái cho Ask The Audience
            if (_gameEngine.AskTheAudience.IsUsed)
            {
                pbAskTheAudience.Image = null;
                pbAskTheAudience.BackColor = System.Drawing.Color.Gray;
                pbAskTheAudience.Enabled = true;
            }
            else
            {
                pbAskTheAudience.BackColor = System.Drawing.Color.Transparent;
                pbAskTheAudience.Enabled = true;
            }
        }

        private void pbFiftyFifty_Click(object sender, EventArgs e)
        {
            if (_currentQuestion == null || _gameEngine.IsGameOver) return;

            if (_gameEngine.FiftyFifty.IsUsed)
            {
                // THÔNG BÁO khi click lần 2
                System.Windows.Forms.MessageBox.Show("Quyền trợ giúp 50:50 đã được sử dụng rồi. Bạn không thể dùng lại quyền này.", "Thông báo", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            // Thực hiện logic trợ giúp
            List<string> optionsToHide = _gameEngine.FiftyFifty.Execute(_currentQuestion);

            foreach (var btn in _answerButtons)
            {
                string option = btn.Name.Substring(btn.Name.Length - 1);
                if (optionsToHide.Contains(option))
                {
                    btn.Visible = false;
                }
            }

            UpdateLifelinesDisplay();
        }

        private void pbPhoneAFriend_Click(object sender, EventArgs e)
        {
            if (_currentQuestion == null || _gameEngine.IsGameOver) return;

            if (_gameEngine.PhoneAFriend.IsUsed)
            {
                // THÔNG BÁO khi click lần 2
                System.Windows.Forms.MessageBox.Show("Quyền trợ giúp Gọi điện đã được sử dụng rồi. Bạn không thể dùng lại quyền này.", "Thông báo", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            string answer = _gameEngine.PhoneAFriend.Execute(_currentQuestion);

            System.Windows.Forms.MessageBox.Show($"Bạn bè nghĩ đáp án đúng là: {answer}", "Gọi điện thoại cho người thân", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);

            UpdateLifelinesDisplay();
        }

        private void pbAskTheAudience_Click(object sender, EventArgs e)
        {
            if (_currentQuestion == null || _gameEngine.IsGameOver) return;

            if (_gameEngine.AskTheAudience.IsUsed)
            {
                // THÔNG BÁO khi click lần 2
                System.Windows.Forms.MessageBox.Show("Quyền trợ giúp Khán giả đã được sử dụng rồi. Bạn không thể dùng lại quyền này.", "Thông báo", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            Dictionary<string, int> results = _gameEngine.AskTheAudience.Execute(_currentQuestion);

            string message = "Khán giả bình chọn:\n";
            foreach (var pair in results.OrderByDescending(p => p.Value))
            {
                message += $"{pair.Key}: {pair.Value}% \n";
            }

            System.Windows.Forms.MessageBox.Show(message, "Hỏi ý kiến khán giả", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);

            UpdateLifelinesDisplay();
        }

        #endregion

        private void lblQuestion_Click(object sender, EventArgs e)
        {
            // Không làm gì
        }
    }
}