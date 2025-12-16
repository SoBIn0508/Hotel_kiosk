namespace Hotel_kiosk
{
    partial class UserControlCheckIn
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
            tbName1 = new TextBox();
            tbNumber1 = new TextBox();
            lblTitle = new Label();
            lblNumber = new Label();
            lblName = new Label();
            btnSubmit = new Button();
            btnCancel = new Button();
            tbId = new TextBox();
            lblId = new Label();
            btnLangJapanese = new Button();
            btnLangChinese = new Button();
            btnLangEnglish = new Button();
            btnLangKorean = new Button();
            btnCallStaff = new Button();
            SuspendLayout();
            // 
            // tbName1
            // 
            tbName1.Location = new Point(430, 296);
            tbName1.Name = "tbName1";
            tbName1.Size = new Size(100, 23);
            tbName1.TabIndex = 0;
            // 
            // tbNumber1
            // 
            tbNumber1.Location = new Point(430, 409);
            tbNumber1.Name = "tbNumber1";
            tbNumber1.Size = new Size(100, 23);
            tbNumber1.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe Script", 26.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(420, 71);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(133, 57);
            lblTitle.TabIndex = 29;
            lblTitle.Text = "체크인\r\n";
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblNumber.Location = new Point(378, 367);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(207, 16);
            lblNumber.TabIndex = 37;
            lblNumber.Text = "▷ 전화번호를 입력하세요.";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblName.Location = new Point(378, 256);
            lblName.Name = "lblName";
            lblName.Size = new Size(175, 16);
            lblName.TabIndex = 38;
            lblName.Text = "▷ 이름을 입력하세요.";
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.Khaki;
            btnSubmit.FlatAppearance.MouseOverBackColor = Color.DarkKhaki;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Location = new Point(624, 468);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(90, 30);
            btnSubmit.TabIndex = 39;
            btnSubmit.Text = "확인";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Khaki;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.DarkKhaki;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(287, 468);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 39;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // tbId
            // 
            tbId.Location = new Point(430, 197);
            tbId.Name = "tbId";
            tbId.Size = new Size(100, 23);
            tbId.TabIndex = 0;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblId.Location = new Point(378, 164);
            lblId.Name = "lblId";
            lblId.Size = new Size(215, 16);
            lblId.TabIndex = 38;
            lblId.Text = "▷ 예약 번호를 입력하세요.";
            // 
            // btnLangJapanese
            // 
            btnLangJapanese.BackColor = Color.LightGoldenrodYellow;
            btnLangJapanese.FlatAppearance.MouseOverBackColor = Color.PaleGoldenrod;
            btnLangJapanese.FlatStyle = FlatStyle.Flat;
            btnLangJapanese.Location = new Point(867, 528);
            btnLangJapanese.Name = "btnLangJapanese";
            btnLangJapanese.Size = new Size(75, 23);
            btnLangJapanese.TabIndex = 40;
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
            btnLangChinese.TabIndex = 41;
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
            btnLangEnglish.TabIndex = 42;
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
            btnLangKorean.TabIndex = 43;
            btnLangKorean.Text = "한국어";
            btnLangKorean.UseVisualStyleBackColor = false;
            btnLangKorean.Click += btnLangKorean_Click;
            // 
            // btnCallStaff
            // 
            btnCallStaff.BackColor = Color.DarkOrange;
            btnCallStaff.FlatStyle = FlatStyle.Flat;
            btnCallStaff.Location = new Point(49, 528);
            btnCallStaff.Name = "btnCallStaff";
            btnCallStaff.Size = new Size(75, 23);
            btnCallStaff.TabIndex = 44;
            btnCallStaff.Text = "직원 호출";
            btnCallStaff.UseVisualStyleBackColor = false;
            btnCallStaff.Click += btnCallStaff_Click;
            // 
            // UserControlCheckIn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            Controls.Add(btnCallStaff);
            Controls.Add(btnLangJapanese);
            Controls.Add(btnLangChinese);
            Controls.Add(btnLangEnglish);
            Controls.Add(btnLangKorean);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(lblId);
            Controls.Add(lblName);
            Controls.Add(lblNumber);
            Controls.Add(lblTitle);
            Controls.Add(tbNumber1);
            Controls.Add(tbId);
            Controls.Add(tbName1);
            Name = "UserControlCheckIn";
            Size = new Size(991, 615);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbName1;
        private TextBox tbNumber1;
        private Label lblTitle;
        private Label lblNumber;
        private Label lblName;
        private Button btnSubmit;
        private Button btnCancel;
        private TextBox tbId;
        private Label lblId;
        private Button btnLangJapanese;
        private Button btnLangChinese;
        private Button btnLangEnglish;
        private Button btnLangKorean;
        private Button btnCallStaff;
    }
}
