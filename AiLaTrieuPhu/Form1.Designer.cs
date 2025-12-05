namespace AiLaTrieuPhu
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblQuestion = new System.Windows.Forms.Label();
            this.btnA = new System.Windows.Forms.Button();
            this.btnB = new System.Windows.Forms.Button();
            this.btnC = new System.Windows.Forms.Button();
            this.btnD = new System.Windows.Forms.Button();
            this.pbFiftyFifty = new System.Windows.Forms.PictureBox();
            this.pbPhoneAFriend = new System.Windows.Forms.PictureBox();
            this.pbAskTheAudience = new System.Windows.Forms.PictureBox();
            this.pnlPrizeBoard = new System.Windows.Forms.Panel();
            this.pnlLifelineArea = new System.Windows.Forms.Panel();
            this.btnWalkAway = new System.Windows.Forms.Button();
            this.btnToggleMusic = new System.Windows.Forms.Button();
            this.pnlQuestionArea = new System.Windows.Forms.Panel();
            this.pnlAnswerArea = new System.Windows.Forms.Panel();
            this.pnlMainGameArea = new System.Windows.Forms.Panel();
            this.lblCurrentWinnings = new System.Windows.Forms.Label();
            this.axWMPBackground = new AxWMPLib.AxWindowsMediaPlayer();
            ((System.ComponentModel.ISupportInitialize)(this.pbFiftyFifty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPhoneAFriend)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAskTheAudience)).BeginInit();
            this.pnlLifelineArea.SuspendLayout();
            this.pnlQuestionArea.SuspendLayout();
            this.pnlAnswerArea.SuspendLayout();
            this.pnlMainGameArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axWMPBackground)).BeginInit();
            this.SuspendLayout();
            // 
            // lblQuestion
            // 
            this.lblQuestion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblQuestion.Location = new System.Drawing.Point(0, 0);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Padding = new System.Windows.Forms.Padding(15);
            this.lblQuestion.Size = new System.Drawing.Size(656, 250);
            this.lblQuestion.TabIndex = 0;
            this.lblQuestion.Text = "Câu 1: Nội dung câu hỏi sẽ hiển thị ở đây.";
            this.lblQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblQuestion.Click += new System.EventHandler(this.lblQuestion_Click);
            // 
            // btnA
            // 
            this.btnA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(70)))), ((int)(((byte)(120)))));
            this.btnA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnA.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnA.ForeColor = System.Drawing.Color.White;
            this.btnA.Location = new System.Drawing.Point(27, 39);
            this.btnA.Name = "btnA";
            this.btnA.Size = new System.Drawing.Size(284, 74);
            this.btnA.TabIndex = 1;
            this.btnA.Text = "A. Đáp án A";
            this.btnA.UseVisualStyleBackColor = false;
            // 
            // btnB
            // 
            this.btnB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(70)))), ((int)(((byte)(120)))));
            this.btnB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnB.ForeColor = System.Drawing.Color.White;
            this.btnB.Location = new System.Drawing.Point(343, 39);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(284, 74);
            this.btnB.TabIndex = 2;
            this.btnB.Text = "B. Đáp án B";
            this.btnB.UseVisualStyleBackColor = false;
            // 
            // btnC
            // 
            this.btnC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(70)))), ((int)(((byte)(120)))));
            this.btnC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnC.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnC.ForeColor = System.Drawing.Color.White;
            this.btnC.Location = new System.Drawing.Point(27, 181);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(284, 74);
            this.btnC.TabIndex = 3;
            this.btnC.Text = "C. Đáp án C";
            this.btnC.UseVisualStyleBackColor = false;
            // 
            // btnD
            // 
            this.btnD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(70)))), ((int)(((byte)(120)))));
            this.btnD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnD.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnD.ForeColor = System.Drawing.Color.White;
            this.btnD.Location = new System.Drawing.Point(343, 181);
            this.btnD.Name = "btnD";
            this.btnD.Size = new System.Drawing.Size(284, 74);
            this.btnD.TabIndex = 4;
            this.btnD.Text = "D. Đáp án D";
            this.btnD.UseVisualStyleBackColor = false;
            // 
            // pbFiftyFifty
            // 
            this.pbFiftyFifty.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbFiftyFifty.BackColor = System.Drawing.Color.Transparent;
            this.pbFiftyFifty.Image = ((System.Drawing.Image)(resources.GetObject("pbFiftyFifty.Image")));
            this.pbFiftyFifty.Location = new System.Drawing.Point(43, 124);
            this.pbFiftyFifty.Name = "pbFiftyFifty";
            this.pbFiftyFifty.Size = new System.Drawing.Size(112, 173);
            this.pbFiftyFifty.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFiftyFifty.TabIndex = 2;
            this.pbFiftyFifty.TabStop = false;
            this.pbFiftyFifty.Click += new System.EventHandler(this.pbFiftyFifty_Click_1);
            // 
            // pbPhoneAFriend
            // 
            this.pbPhoneAFriend.BackColor = System.Drawing.Color.Transparent;
            this.pbPhoneAFriend.Image = ((System.Drawing.Image)(resources.GetObject("pbPhoneAFriend.Image")));
            this.pbPhoneAFriend.Location = new System.Drawing.Point(43, 296);
            this.pbPhoneAFriend.Name = "pbPhoneAFriend";
            this.pbPhoneAFriend.Size = new System.Drawing.Size(112, 133);
            this.pbPhoneAFriend.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPhoneAFriend.TabIndex = 1;
            this.pbPhoneAFriend.TabStop = false;
            // 
            // pbAskTheAudience
            // 
            this.pbAskTheAudience.BackColor = System.Drawing.Color.Transparent;
            this.pbAskTheAudience.Image = ((System.Drawing.Image)(resources.GetObject("pbAskTheAudience.Image")));
            this.pbAskTheAudience.Location = new System.Drawing.Point(43, 425);
            this.pbAskTheAudience.Name = "pbAskTheAudience";
            this.pbAskTheAudience.Size = new System.Drawing.Size(112, 131);
            this.pbAskTheAudience.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbAskTheAudience.TabIndex = 0;
            this.pbAskTheAudience.TabStop = false;
            // 
            // pnlPrizeBoard
            // 
            this.pnlPrizeBoard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(25)))), ((int)(((byte)(50)))));
            this.pnlPrizeBoard.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlPrizeBoard.Location = new System.Drawing.Point(928, 20);
            this.pnlPrizeBoard.Name = "pnlPrizeBoard";
            this.pnlPrizeBoard.Size = new System.Drawing.Size(251, 660);
            this.pnlPrizeBoard.TabIndex = 8;
            // 
            // pnlLifelineArea
            // 
            this.pnlLifelineArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(25)))), ((int)(((byte)(50)))));
            this.pnlLifelineArea.Controls.Add(this.btnWalkAway);
            this.pnlLifelineArea.Controls.Add(this.pbAskTheAudience);
            this.pnlLifelineArea.Controls.Add(this.pbPhoneAFriend);
            this.pnlLifelineArea.Controls.Add(this.pbFiftyFifty);
            this.pnlLifelineArea.Controls.Add(this.btnToggleMusic);
            this.pnlLifelineArea.Location = new System.Drawing.Point(19, 20);
            this.pnlLifelineArea.Name = "pnlLifelineArea";
            this.pnlLifelineArea.Size = new System.Drawing.Size(201, 660);
            this.pnlLifelineArea.TabIndex = 9;
            // 
            // btnWalkAway
            // 
            this.btnWalkAway.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnWalkAway.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.btnWalkAway.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWalkAway.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWalkAway.ForeColor = System.Drawing.Color.White;
            this.btnWalkAway.Location = new System.Drawing.Point(3, 591);
            this.btnWalkAway.Name = "btnWalkAway";
            this.btnWalkAway.Size = new System.Drawing.Size(195, 50);
            this.btnWalkAway.TabIndex = 12;
            this.btnWalkAway.Text = "Dừng Cuộc Chơi";
            this.btnWalkAway.UseVisualStyleBackColor = false;
            // 
            // btnToggleMusic
            // 
            this.btnToggleMusic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(100)))), ((int)(((byte)(50)))));
            this.btnToggleMusic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleMusic.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggleMusic.ForeColor = System.Drawing.Color.Transparent;
            this.btnToggleMusic.Location = new System.Drawing.Point(0, 78);
            this.btnToggleMusic.Name = "btnToggleMusic";
            this.btnToggleMusic.Size = new System.Drawing.Size(198, 40);
            this.btnToggleMusic.TabIndex = 13;
            this.btnToggleMusic.UseVisualStyleBackColor = false;
            this.btnToggleMusic.Click += new System.EventHandler(this.btnToggleMusic_Click);
            // 
            // pnlQuestionArea
            // 
            this.pnlQuestionArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(80)))));
            this.pnlQuestionArea.Controls.Add(this.lblQuestion);
            this.pnlQuestionArea.Location = new System.Drawing.Point(246, 141);
            this.pnlQuestionArea.Name = "pnlQuestionArea";
            this.pnlQuestionArea.Size = new System.Drawing.Size(656, 250);
            this.pnlQuestionArea.TabIndex = 10;
            // 
            // pnlAnswerArea
            // 
            this.pnlAnswerArea.BackColor = System.Drawing.Color.Transparent;
            this.pnlAnswerArea.Controls.Add(this.btnD);
            this.pnlAnswerArea.Controls.Add(this.btnC);
            this.pnlAnswerArea.Controls.Add(this.btnB);
            this.pnlAnswerArea.Controls.Add(this.btnA);
            this.pnlAnswerArea.Location = new System.Drawing.Point(246, 406);
            this.pnlAnswerArea.Name = "pnlAnswerArea";
            this.pnlAnswerArea.Size = new System.Drawing.Size(656, 283);
            this.pnlAnswerArea.TabIndex = 11;
            // 
            // pnlMainGameArea
            // 
            this.pnlMainGameArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(25)))), ((int)(((byte)(50)))));
            this.pnlMainGameArea.Controls.Add(this.lblCurrentWinnings);
            this.pnlMainGameArea.Controls.Add(this.pnlPrizeBoard);
            this.pnlMainGameArea.Controls.Add(this.pnlAnswerArea);
            this.pnlMainGameArea.Controls.Add(this.pnlQuestionArea);
            this.pnlMainGameArea.Controls.Add(this.pnlLifelineArea);
            this.pnlMainGameArea.Location = new System.Drawing.Point(100, 50);
            this.pnlMainGameArea.Name = "pnlMainGameArea";
            this.pnlMainGameArea.Size = new System.Drawing.Size(1200, 700);
            this.pnlMainGameArea.TabIndex = 12;
            // 
            // lblCurrentWinnings
            // 
            this.lblCurrentWinnings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCurrentWinnings.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentWinnings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(220)))), ((int)(((byte)(0)))));
            this.lblCurrentWinnings.Location = new System.Drawing.Point(297, 20);
            this.lblCurrentWinnings.Name = "lblCurrentWinnings";
            this.lblCurrentWinnings.Size = new System.Drawing.Size(550, 50);
            this.lblCurrentWinnings.TabIndex = 13;
            this.lblCurrentWinnings.Text = "Tiền Thưởng Hiện Tại: 0 VNĐ";
            this.lblCurrentWinnings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // axWMPBackground
            // 
            this.axWMPBackground.Enabled = true;
            this.axWMPBackground.Location = new System.Drawing.Point(0, 0);
            this.axWMPBackground.Name = "axWMPBackground";
            this.axWMPBackground.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWMPBackground.OcxState")));
            this.axWMPBackground.Size = new System.Drawing.Size(10, 10);
            this.axWMPBackground.TabIndex = 13;
            this.axWMPBackground.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(20)))), ((int)(((byte)(40)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1388, 800);
            this.Controls.Add(this.pnlMainGameArea);
            this.Controls.Add(this.axWMPBackground);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.Text = "Ai Là Triệu Phú";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbFiftyFifty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPhoneAFriend)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAskTheAudience)).EndInit();
            this.pnlLifelineArea.ResumeLayout(false);
            this.pnlQuestionArea.ResumeLayout(false);
            this.pnlAnswerArea.ResumeLayout(false);
            this.pnlMainGameArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.axWMPBackground)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        // Khai báo biến
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnD;
        public System.Windows.Forms.PictureBox pbFiftyFifty;
        public System.Windows.Forms.PictureBox pbPhoneAFriend;
        public System.Windows.Forms.PictureBox pbAskTheAudience;
        private System.Windows.Forms.Panel pnlPrizeBoard;
        private System.Windows.Forms.Panel pnlLifelineArea;
        private System.Windows.Forms.Panel pnlQuestionArea;
        private System.Windows.Forms.Panel pnlAnswerArea;
        private System.Windows.Forms.Button btnWalkAway;
        private System.Windows.Forms.Panel pnlMainGameArea;
        private System.Windows.Forms.Label lblCurrentWinnings;
        private System.Windows.Forms.Button btnToggleMusic;
        private AxWMPLib.AxWindowsMediaPlayer axWMPBackground;
    }
}