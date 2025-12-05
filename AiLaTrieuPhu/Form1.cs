using AiLaTrieuPhu.BUS; // Chứa GameEngine, PrizeManager, HighScoreManager
using AiLaTrieuPhu.DTO; // Chứa CauHoi
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace AiLaTrieuPhu
{
    public partial class Form1 : Form
    {
        // ⚠️ XÁC NHẬN LẠI ĐƯỜNG DẪN THƯ MỤC CHỨA CÁC FILE MP3 CỦA BẠN
        private const string SOUND_BASE_PATH = "C:\\C#Winform\\AiLaTrieuPhu\\AiLaTrieuPhu\\bin\\Debug\\Music";

        private GameEngine _gameEngine;
        private CauHoi _currentQuestion;
        private readonly string _playerName;
        private Button _correctButton;

        // Biến để quản lý các Label tiền thưởng
        private Label[] _prizeLabels;

        // Biến quản lý trạng thái nhạc
        private bool _isMusicPlaying = true;
        private string _currentMusicFile = "music-wait.mp3"; // Tên file nhạc hiện tại đang phát

        // CÁC THAM SỐ CẤU HÌNH THỜI GIAN
        private const int DELAY_ANSWER_CHECK_MS = 1500;
        private const int DELAY_CORRECT_ANSWER_MS = 2500; // Thời gian chờ để nhạc đúng phát xong
        private const int DELAY_LOAD_NEXT_MS = 1000; // Thời gian chờ khi thua cuộc

        public Form1(string playerName)
        {
            InitializeComponent();
            _playerName = playerName;

            // Khởi tạo Game Engine
            _gameEngine = new GameEngine();

            this.Text = "Ai Là Triệu Phú - Người chơi: " + _playerName;
            this.StartPosition = FormStartPosition.CenterScreen;

            // ✅ BỔ SUNG: Gán sự kiện FormClosing để xử lý tắt nhạc
            this.FormClosing += Form1_FormClosing;

            // Gắn các sự kiện (Resize, Click buttons...)
            SetupUIHandlers();

            // Khởi tạo Bảng Tiền Thưởng (Danh sách bên phải)
            InitializePrizeBoard();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Căn giữa Panel Game ngay khi Form load
            CenterMainGameArea();
            StartGame();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterMainGameArea();
        }

        private void SetupUIHandlers()
        {
            // Gán sự kiện cho các nút
            this.Resize += Form1_Resize;
            btnA.Click += AnswerButton_Click;
            btnB.Click += AnswerButton_Click;
            btnC.Click += AnswerButton_Click;
            btnD.Click += AnswerButton_Click;
            pbFiftyFifty.Click += Lifeline_5050_Click;
            pbPhoneAFriend.Click += Lifeline_Phone_Click;
            pbAskTheAudience.Click += Lifeline_Audience_Click;
            btnWalkAway.Click += BtnWalkAway_Click;

            // Gán sự kiện nhạc (Đảm bảo chỉ gán 1 lần)
            btnToggleMusic.Click -= btnToggleMusic_Click;
            btnToggleMusic.Click += btnToggleMusic_Click;
        }

        private void StartGame()
        {
            _gameEngine.ResetGame();

            // Sửa lỗi: Cập nhật trạng thái nút nhạc ngay khi vào game
            UpdateMusicButtonUI();

            LoadQuestion();

            if (!this.IsDisposed)
            {
                PlayBackgroundMusic("music-wait.mp3"); // Hoặc nhạc chờ
            }
        }

        #region Xử lý Giao Diện (Căn Giữa & Bảng Tiền Thưởng)

        private void CenterMainGameArea()
        {
            if (pnlMainGameArea != null)
            {
                pnlMainGameArea.Left = (this.ClientSize.Width - pnlMainGameArea.Width) / 2;
                pnlMainGameArea.Top = (this.ClientSize.Height - pnlMainGameArea.Height) / 2;
            }
        }

        private void InitializePrizeBoard()
        {
            if (pnlPrizeBoard == null) return;

            pnlPrizeBoard.Controls.Clear();
            _prizeLabels = new Label[15];

            int labelHeight = pnlPrizeBoard.Height / 15;
            int labelWidth = pnlPrizeBoard.Width;

            for (int i = 0; i < 15; i++)
            {
                int level = 15 - i; // Vẽ từ câu 15 xuống câu 1
                decimal prize = PrizeManager.GetPrizeForLevel(level);

                Label lbl = new Label();
                lbl.Text = $"{level}. {prize.ToString("N0")} VNĐ";
                lbl.AutoSize = false;
                lbl.TextAlign = ContentAlignment.MiddleLeft;
                lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lbl.ForeColor = Color.Orange;
                lbl.BackColor = Color.Transparent;

                // Vị trí
                lbl.Size = new Size(labelWidth, labelHeight);
                lbl.Location = new Point(0, i * labelHeight);

                // Tô màu các mốc quan trọng (5, 10, 15)
                if (level % 5 == 0)
                {
                    lbl.ForeColor = Color.White;
                }

                pnlPrizeBoard.Controls.Add(lbl);
                _prizeLabels[level - 1] = lbl; // Lưu lại để highlight sau này (index 0 là level 1)
            }
        }

        private void UpdatePrizeDisplay()
        {
            if (_prizeLabels == null) return;

            int currentLevelIndex = _gameEngine.CurrentLevel - 1;

            for (int i = 0; i < 15; i++)
            {
                Label lbl = _prizeLabels[i];
                if (i == currentLevelIndex)
                {
                    // Câu đang chơi: Nổi bật
                    lbl.BackColor = Color.Orange;
                    lbl.ForeColor = Color.Black;
                }
                else if (i < currentLevelIndex)
                {
                    // Câu đã qua: Màu xám
                    lbl.BackColor = Color.Transparent;
                    lbl.ForeColor = Color.Gray;
                }
                else
                {
                    // Câu chưa tới: Màu mặc định
                    lbl.BackColor = Color.Transparent;
                    lbl.ForeColor = (i + 1) % 5 == 0 ? Color.White : Color.Orange;
                }
            }
        }

        #endregion

        #region Xử lý Nhạc (Windows Media Player) - ĐÃ SỬA LỖI ÂM THANH

        private void UpdateMusicButtonUI()
        {
            if (_isMusicPlaying)
            {
                btnToggleMusic.Text = "Tắt Nhạc 🔇";
                btnToggleMusic.BackColor = Color.IndianRed;
            }
            else
            {
                btnToggleMusic.Text = "Bật Nhạc 🔊";
                btnToggleMusic.BackColor = Color.ForestGreen;
            }
        }

        private void PlayBackgroundMusic(string fileName)
        {
            _currentMusicFile = fileName; // Lưu lại bài nhạc hiện tại

            // 🛑 CHỈ PHÁT NẾU TRẠNG THÁI CHO PHÉP
            if (!_isMusicPlaying) return;

            if (axWMPBackground == null) return;

            try
            {
                string path = Path.Combine(SOUND_BASE_PATH, fileName);

                if (File.Exists(path))
                {
                    // Tối ưu: Nếu đang chơi đúng bài này rồi thì không load lại
                    if (axWMPBackground.URL == path && axWMPBackground.playState == WMPLib.WMPPlayState.wmppsPlaying)
                        return;

                    axWMPBackground.URL = path;
                    axWMPBackground.settings.setMode("loop", true);
                    axWMPBackground.Ctlcontrols.play();
                }
            }
            catch { }
        }

        private void StopBackgroundMusic()
        {
            if (axWMPBackground == null) return;
            try
            {
                axWMPBackground.Ctlcontrols.stop();
            }
            catch { }
        }

        private void btnToggleMusic_Click(object sender, EventArgs e)
        {
            // Đảo ngược trạng thái
            _isMusicPlaying = !_isMusicPlaying;

            // Cập nhật giao diện ngay lập tức
            UpdateMusicButtonUI();

            if (_isMusicPlaying)
            {
                // Nếu bật lại -> Phát bài nhạc gần nhất
                PlayBackgroundMusic(_currentMusicFile);
            }
            else
            {
                // Nếu tắt -> Dừng ngay lập tức
                StopBackgroundMusic();
            }
        }

        #endregion

        #region Xử lý Câu hỏi và Đáp án

        private async void LoadQuestion()
        {
            ResetAnswerButtons();

            _currentQuestion = _gameEngine.LoadNextQuestion();

            // Xử lý game over (thắng tuyệt đối hoặc lỗi DB)
            if (_gameEngine.IsGameOver)
            {
                if (_gameEngine.CurrentLevel > 15) await HandleWinGame();
                else this.Close();
                return;
            }

            if (_currentQuestion == null)
            {
                MessageBox.Show("Lỗi tải câu hỏi.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            string prizeAmount = PrizeManager.GetPrizeForLevel(_gameEngine.CurrentLevel).ToString("N0");
            lblQuestion.Text = $"Câu {_gameEngine.CurrentLevel}\n{_currentQuestion.NoiDung}";

            btnA.Text = "A. " + _currentQuestion.DapAnA;
            btnB.Text = "B. " + _currentQuestion.DapAnB;
            btnC.Text = "C. " + _currentQuestion.DapAnC;
            btnD.Text = "D. " + _currentQuestion.DapAnD;

            lblCurrentWinnings.Text = $"Tiền thưởng tích lũy: {_gameEngine.CurrentPrize.ToString("N0")} VNĐ";

            _correctButton = GetButtonByOption(_currentQuestion.DapAnDung);

            btnA.Visible = btnB.Visible = btnC.Visible = btnD.Visible = true;

            // Cập nhật highlight danh sách tiền thưởng
            UpdatePrizeDisplay();
        }

        private void ResetAnswerButtons()
        {
            btnA.BackColor = btnB.BackColor = btnC.BackColor = btnD.BackColor = Color.FromArgb(50, 70, 120);
            btnA.Enabled = btnB.Enabled = btnC.Enabled = btnD.Enabled = true;

            // Cập nhật trạng thái trợ giúp
            pbFiftyFifty.Enabled = !_gameEngine.FiftyFifty.IsUsed;
            pbPhoneAFriend.Enabled = !_gameEngine.PhoneAFriend.IsUsed;
            pbAskTheAudience.Enabled = !_gameEngine.AskTheAudience.IsUsed;

            btnWalkAway.Enabled = true;
        }

        private Button GetButtonByOption(string option)
        {
            if (option == "A") return btnA;
            if (option == "B") return btnB;
            if (option == "C") return btnC;
            if (option == "D") return btnD;
            return null;
        }

        private string GetOptionByButton(Button btn)
        {
            if (btn == btnA) return "A";
            if (btn == btnB) return "B";
            if (btn == btnC) return "C";
            if (btn == btnD) return "D";
            return "";
        }

        private async void AnswerButton_Click(object sender, EventArgs e)
        {
            Button selectedButton = (Button)sender;
            string selectedOption = GetOptionByButton(selectedButton);

            EnableAnswerButtons(false);
            btnWalkAway.Enabled = false;

            selectedButton.BackColor = Color.Yellow;

            await Task.Delay(DELAY_ANSWER_CHECK_MS);

            if (selectedOption == _currentQuestion.DapAnDung)
            {
                await HandleCorrectAnswer(selectedButton);
            }
            else
            {
                await HandleWrongAnswer(selectedButton);
            }
        }

        private async Task HandleCorrectAnswer(Button selectedButton)
        {
            // 1. Tắt nhạc nền ngay lập tức để chuyển sang nhạc đúng
            StopBackgroundMusic();

            // 2. Phát nhạc đúng
            PlayBackgroundMusic("music-correct.mp3");

            selectedButton.BackColor = Color.Green;

            _gameEngine.ConfirmCorrectAnswer();
            lblCurrentWinnings.Text = $"Tiền thưởng tích lũy: {_gameEngine.CurrentPrize.ToString("N0")} VNĐ";

            // 3. Chờ đợi để nhạc đúng phát xong hoàn toàn
            await Task.Delay(DELAY_CORRECT_ANSWER_MS);

            // 4. Load câu hỏi tiếp theo
            LoadQuestion();

            // 5. Phát nhạc nền mới (PlayBackgroundMusic sẽ tự check _isMusicPlaying)
            PlayBackgroundMusic("music-wait.mp3");
        }

        private async Task HandleWrongAnswer(Button selectedButton)
        {
            // 1. Tắt nhạc nền ngay lập tức để chuyển sang nhạc sai
            StopBackgroundMusic();

            // 2. Phát nhạc sai
            PlayBackgroundMusic("music-error.mp3");

            selectedButton.BackColor = Color.Red;
            if (_correctButton != null) _correctButton.BackColor = Color.Green;

            decimal finalPrize = PrizeManager.GetFinalPrize(_gameEngine.CurrentLevel - 1);

            if (finalPrize > 0)
            {
                // Logic lưu điểm khi trả lời sai
                HighScoreManager.AddHighScore(_playerName, (long)finalPrize);
            }

            MessageBox.Show($"Rất tiếc, bạn đã trả lời sai! Đáp án đúng: {_currentQuestion.DapAnDung}.\n" +
                            $"Bạn mang về số tiền: {finalPrize.ToString("N0")} VNĐ.", "Thua Cuộc", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 3. Chờ đợi để nhạc sai phát xong
            await Task.Delay(DELAY_LOAD_NEXT_MS);

            // 4. Đóng Form
            this.Close();
        }

        private async Task HandleWinGame()
        {
            decimal finalPrize = PrizeManager.GetPrizeForLevel(15);

            // Logic lưu điểm khi thắng
            HighScoreManager.AddHighScore(_playerName, (long)finalPrize);

            StopBackgroundMusic();
            PlayBackgroundMusic("music-win.mp3");

            MessageBox.Show($"Xin chúc mừng, bạn đã trở thành TRIỆU PHÚ!\nTiền thưởng: {finalPrize.ToString("N0")} VNĐ!", "Chiến Thắng Tuyệt Đối", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await Task.Delay(DELAY_LOAD_NEXT_MS);
            this.Close();
        }

        private void BtnWalkAway_Click(object sender, EventArgs e)
        {
            decimal walkingPrize = _gameEngine.CurrentPrize;

            if (MessageBox.Show($"Bạn có chắc chắn muốn DỪNG CUỘC CHƠI? Bạn sẽ mang về: {walkingPrize.ToString("N0")} VNĐ.", "Dừng Cuộc Chơi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (walkingPrize > 0)
                {
                    // Logic lưu điểm khi dừng cuộc chơi
                    HighScoreManager.AddHighScore(_playerName, (long)walkingPrize);
                }
                MessageBox.Show($"Bạn đã dừng cuộc chơi. Tiền thưởng: {walkingPrize.ToString("N0")} VNĐ.", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        #endregion

        #region Xử lý Trợ Giúp (Lifelines)

        private void EnableAnswerButtons(bool enabled)
        {
            btnA.Enabled = enabled && btnA.Visible;
            btnB.Enabled = enabled && btnB.Visible;
            btnC.Enabled = enabled && btnC.Visible;
            btnD.Enabled = enabled && btnD.Visible;
        }

        private void Lifeline_5050_Click(object sender, EventArgs e)
        {
            if (!_gameEngine.FiftyFifty.IsUsed && MessageBox.Show("Dùng Trợ giúp 50:50?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                List<string> optionsToHide = _gameEngine.FiftyFifty.Execute(_currentQuestion);
                if (optionsToHide != null && optionsToHide.Count == 2)
                {
                    foreach (string option in optionsToHide)
                    {
                        Button btn = GetButtonByOption(option);
                        if (btn != null)
                        {
                            btn.Visible = false;
                            btn.Enabled = false;
                        }
                    }
                }
                pbFiftyFifty.Enabled = false;
            }
        }

        private void Lifeline_Phone_Click(object sender, EventArgs e)
        {
            if (!_gameEngine.PhoneAFriend.IsUsed && MessageBox.Show("Dùng Trợ giúp Gọi điện thoại cho người thân?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string advice = _gameEngine.PhoneAFriend.Execute(_currentQuestion);
                MessageBox.Show($"Người thân của bạn tin rằng đáp án là: **{advice}**.", "Trợ giúp Gọi điện thoại cho người thân", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pbPhoneAFriend.Enabled = false;
            }
        }

        private void Lifeline_Audience_Click(object sender, EventArgs e)
        {
            if (!_gameEngine.AskTheAudience.IsUsed && MessageBox.Show("Dùng Trợ giúp Hỏi ý kiến khán giả?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Dictionary<string, int> results = _gameEngine.AskTheAudience.Execute(_currentQuestion);
                string message = "Kết quả bình chọn của khán giả:\n";
                foreach (var kvp in results.OrderByDescending(x => x.Value))
                {
                    message += $"{kvp.Key}: {kvp.Value}%\n";
                }
                MessageBox.Show(message, "Trợ giúp Hỏi ý kiến khán giả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pbAskTheAudience.Enabled = false;
            }
        }

        #endregion

        // Giữ lại các phương thức tự sinh để tránh lỗi Designer
        private void lblQuestion_Click(object sender, EventArgs e) { }
        private void pbFiftyFifty_Click_1(object sender, EventArgs e) { }

        // ✅ PHƯƠNG THỨC XỬ LÝ ĐÓNG FORM ĐỂ TẮT NHẠC NỀN
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 1. Dừng nhạc đang phát
            StopBackgroundMusic();

            // 2. Hủy đối tượng Media Player Control để giải phóng tài nguyên hệ thống
            if (axWMPBackground != null)
            {
                try
                {
                    axWMPBackground.Ctlcontrols.stop(); // Dừng lần nữa
                    axWMPBackground.close(); // Đóng Media Player
                    axWMPBackground.Dispose(); // Giải phóng tài nguyên
                }
                catch { /* Bắt lỗi nếu đối tượng đã bị Dispose hoặc lỗi khác */ }
            }
        }
    }
}