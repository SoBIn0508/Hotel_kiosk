namespace Hotel_kiosk
{
    partial class UserControlReservationSummary
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            lblSummary = new Label();
            lblTitle = new Label();
            btnBack = new Button();
            panelCheckIn = new Panel();
            btnCallStaff = new Button();
            btnLangJapanese = new Button();
            btnLangChinese = new Button();
            btnLangEnglish = new Button();
            btnLangKorean = new Button();
            panelCheckIn.SuspendLayout();
            SuspendLayout();
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblSummary.Location = new Point(340, 173);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(17, 21);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "-";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("맑은 고딕", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(399, 70);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(183, 50);
            lblTitle.TabIndex = 13;
            lblTitle.Text = "결제 완료";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Khaki;
            btnBack.FlatAppearance.MouseOverBackColor = Color.DarkKhaki;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Location = new Point(452, 491);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(90, 30);
            btnBack.TabIndex = 14;
            btnBack.Text = "메인으로";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // panelCheckIn
            // 
            panelCheckIn.BackColor = Color.Ivory;
            panelCheckIn.Controls.Add(btnCallStaff);
            panelCheckIn.Controls.Add(btnLangJapanese);
            panelCheckIn.Controls.Add(btnLangChinese);
            panelCheckIn.Controls.Add(btnLangEnglish);
            panelCheckIn.Controls.Add(btnLangKorean);
            panelCheckIn.Controls.Add(lblTitle);
            panelCheckIn.Controls.Add(lblSummary);
            panelCheckIn.Controls.Add(btnBack);
            panelCheckIn.Dock = DockStyle.Fill;
            panelCheckIn.Location = new Point(0, 0);
            panelCheckIn.Name = "panelCheckIn";
            panelCheckIn.Size = new Size(991, 615);
            panelCheckIn.TabIndex = 15;
            // 
            // btnCallStaff
            // 
            btnCallStaff.BackColor = Color.DarkOrange;
            btnCallStaff.FlatStyle = FlatStyle.Flat;
            btnCallStaff.Location = new Point(49, 528);
            btnCallStaff.Name = "btnCallStaff";
            btnCallStaff.Size = new Size(75, 23);
            btnCallStaff.TabIndex = 55;
            btnCallStaff.Text = "직원 호출";
            btnCallStaff.UseVisualStyleBackColor = false;
            btnCallStaff.Click += btnCallStaff_Click;
            // 
            // btnLangJapanese
            // 
            btnLangJapanese.BackColor = Color.LightGoldenrodYellow;
            btnLangJapanese.FlatAppearance.MouseOverBackColor = Color.PaleGoldenrod;
            btnLangJapanese.FlatStyle = FlatStyle.Flat;
            btnLangJapanese.Location = new Point(867, 528);
            btnLangJapanese.Name = "btnLangJapanese";
            btnLangJapanese.Size = new Size(75, 23);
            btnLangJapanese.TabIndex = 51;
            btnLangJapanese.Text = "日本語";
            btnLangJapanese.UseVisualStyleBackColor = false;
            btnLangJapanese.Click += btnLangJapanese_Click;
            // 
            // btnLangChinese
            // 
            btnLangChinese.BackColor = Color.LightGoldenrodYellow;
            btnLangChinese.FlatAppearance.MouseOverBackColor = Color.PaleGoldenrod;
            btnLangChinese.FlatStyle = FlatStyle.Flat;
            btnLangChinese.Location = new Point(786, 528);
            btnLangChinese.Name = "btnLangChinese";
            btnLangChinese.Size = new Size(75, 23);
            btnLangChinese.TabIndex = 52;
            btnLangChinese.Text = "中文";
            btnLangChinese.UseVisualStyleBackColor = false;
            btnLangChinese.Click += btnLangChinese_Click;
            // 
            // btnLangEnglish
            // 
            btnLangEnglish.BackColor = Color.LightGoldenrodYellow;
            btnLangEnglish.FlatAppearance.MouseOverBackColor = Color.PaleGoldenrod;
            btnLangEnglish.FlatStyle = FlatStyle.Flat;
            btnLangEnglish.Location = new Point(705, 529);
            btnLangEnglish.Name = "btnLangEnglish";
            btnLangEnglish.Size = new Size(75, 23);
            btnLangEnglish.TabIndex = 53;
            btnLangEnglish.Text = "English";
            btnLangEnglish.UseVisualStyleBackColor = false;
            btnLangEnglish.Click += btnLangEnglish_Click;
            // 
            // btnLangKorean
            // 
            btnLangKorean.BackColor = Color.LightGoldenrodYellow;
            btnLangKorean.FlatAppearance.MouseOverBackColor = Color.PaleGoldenrod;
            btnLangKorean.FlatStyle = FlatStyle.Flat;
            btnLangKorean.Location = new Point(624, 528);
            btnLangKorean.Name = "btnLangKorean";
            btnLangKorean.Size = new Size(75, 23);
            btnLangKorean.TabIndex = 54;
            btnLangKorean.Text = "한국어";
            btnLangKorean.UseVisualStyleBackColor = false;
            btnLangKorean.Click += btnLangKorean_Click;
            // 
            // UserControlReservationSummary
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelCheckIn);
            Name = "UserControlReservationSummary";
            Size = new Size(991, 615);
            panelCheckIn.ResumeLayout(false);
            panelCheckIn.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblSummary;
        private Label lblTitle;
        private Button btnBack;
        private Panel panelCheckIn;
        private Button btnLangJapanese;
        private Button btnLangChinese;
        private Button btnLangEnglish;
        private Button btnLangKorean;
        private Button btnCallStaff;
    }
}
