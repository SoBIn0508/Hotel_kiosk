namespace Hotel_kiosk
{
    partial class Hotel_Main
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
            panelMain = new Panel();
            label2 = new Label();
            btnCallStaff = new Button();
            btnLangJapanese = new Button();
            btnLangChinese = new Button();
            btnLangEnglish = new Button();
            btnLangKorean = new Button();
            btnCheckIn = new Button();
            btnReservation = new Button();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.Ivory;
            panelMain.Controls.Add(label2);
            panelMain.Controls.Add(btnCallStaff);
            panelMain.Controls.Add(btnLangJapanese);
            panelMain.Controls.Add(btnLangChinese);
            panelMain.Controls.Add(btnLangEnglish);
            panelMain.Controls.Add(btnLangKorean);
            panelMain.Controls.Add(btnCheckIn);
            panelMain.Controls.Add(btnReservation);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(991, 615);
            panelMain.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe Script", 36F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(339, 99);
            label2.Name = "label2";
            label2.Size = new Size(328, 80);
            label2.TabIndex = 19;
            label2.Text = "Moble Hotel";
            // 
            // btnCallStaff
            // 
            btnCallStaff.BackColor = Color.SandyBrown;
            btnCallStaff.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 0);
            btnCallStaff.FlatStyle = FlatStyle.Flat;
            btnCallStaff.Location = new Point(49, 528);
            btnCallStaff.Name = "btnCallStaff";
            btnCallStaff.Size = new Size(75, 23);
            btnCallStaff.TabIndex = 18;
            btnCallStaff.Text = "직원호출";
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
            btnLangJapanese.TabIndex = 14;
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
            btnLangChinese.TabIndex = 15;
            btnLangChinese.Text = "中文";
            btnLangChinese.UseVisualStyleBackColor = false;
            btnLangChinese.Click += btnLangChinese_Click;
            // 
            // btnLangEnglish
            // 
            btnLangEnglish.BackColor = Color.LightGoldenrodYellow;
            btnLangEnglish.FlatAppearance.MouseOverBackColor = Color.PaleGoldenrod;
            btnLangEnglish.FlatStyle = FlatStyle.Flat;
            btnLangEnglish.Location = new Point(705, 528);
            btnLangEnglish.Name = "btnLangEnglish";
            btnLangEnglish.Size = new Size(75, 23);
            btnLangEnglish.TabIndex = 16;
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
            btnLangKorean.TabIndex = 17;
            btnLangKorean.Text = "한국어";
            btnLangKorean.UseVisualStyleBackColor = false;
            btnLangKorean.Click += btnLangKorean_Click;
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.Khaki;
            btnCheckIn.FlatAppearance.MouseOverBackColor = Color.DarkKhaki;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnCheckIn.ForeColor = Color.Black;
            btnCheckIn.Location = new Point(561, 274);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(233, 100);
            btnCheckIn.TabIndex = 12;
            btnCheckIn.Text = "체크인";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnReservation
            // 
            btnReservation.BackColor = Color.Khaki;
            btnReservation.FlatAppearance.MouseOverBackColor = Color.DarkKhaki;
            btnReservation.FlatStyle = FlatStyle.Flat;
            btnReservation.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnReservation.Location = new Point(210, 274);
            btnReservation.Name = "btnReservation";
            btnReservation.Size = new Size(233, 100);
            btnReservation.TabIndex = 13;
            btnReservation.Text = "예약하기";
            btnReservation.UseVisualStyleBackColor = false;
            btnReservation.Click += btnReservation_Click;
            // 
            // Hotel_Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelMain);
            Name = "Hotel_Main";
            Size = new Size(991, 615);
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Label label2;
        private Button btnCallStaff;
        private Button btnLangJapanese;
        private Button btnLangChinese;
        private Button btnLangEnglish;
        private Button btnLangKorean;
        private Button btnCheckIn;
        private Button btnReservation;
    }
}
