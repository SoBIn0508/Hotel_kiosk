namespace Hotel_kiosk
{
    partial class Pay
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
            lblPay = new Label();
            panelPay = new Panel();
            btnLangJapanese = new Button();
            btnLangChinese = new Button();
            btnLangEnglish = new Button();
            btnLangKorean = new Button();
            btnCancel = new Button();
            btnCallStaff = new Button();
            btnToss = new Button();
            btnPayco = new Button();
            btnNaverPay = new Button();
            btnSamsung = new Button();
            btnKakaoPay = new Button();
            btnCard = new Button();
            lblStaff = new Label();
            lblAmount = new Label();
            panelPay.SuspendLayout();
            SuspendLayout();
            // 
            // lblPay
            // 
            lblPay.AutoSize = true;
            lblPay.Font = new Font("맑은 고딕", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblPay.Location = new Point(260, 71);
            lblPay.Name = "lblPay";
            lblPay.Size = new Size(455, 50);
            lblPay.TabIndex = 29;
            lblPay.Text = "결제 수단을 선택해주세요";
            // 
            // panelPay
            // 
            panelPay.BackColor = Color.Ivory;
            panelPay.Controls.Add(btnLangJapanese);
            panelPay.Controls.Add(btnLangChinese);
            panelPay.Controls.Add(btnLangEnglish);
            panelPay.Controls.Add(btnLangKorean);
            panelPay.Controls.Add(btnCancel);
            panelPay.Controls.Add(btnCallStaff);
            panelPay.Controls.Add(btnToss);
            panelPay.Controls.Add(btnPayco);
            panelPay.Controls.Add(btnNaverPay);
            panelPay.Controls.Add(btnSamsung);
            panelPay.Controls.Add(btnKakaoPay);
            panelPay.Controls.Add(btnCard);
            panelPay.Controls.Add(lblStaff);
            panelPay.Controls.Add(lblAmount);
            panelPay.Controls.Add(lblPay);
            panelPay.Dock = DockStyle.Fill;
            panelPay.Location = new Point(0, 0);
            panelPay.Name = "panelPay";
            panelPay.Size = new Size(991, 615);
            panelPay.TabIndex = 30;
            // 
            // btnLangJapanese
            // 
            btnLangJapanese.BackColor = Color.LightGoldenrodYellow;
            btnLangJapanese.FlatAppearance.MouseOverBackColor = Color.PaleGoldenrod;
            btnLangJapanese.FlatStyle = FlatStyle.Flat;
            btnLangJapanese.Location = new Point(848, 512);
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
            btnLangChinese.Location = new Point(767, 512);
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
            btnLangEnglish.Location = new Point(686, 512);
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
            btnLangKorean.Location = new Point(605, 512);
            btnLangKorean.Name = "btnLangKorean";
            btnLangKorean.Size = new Size(75, 23);
            btnLangKorean.TabIndex = 54;
            btnLangKorean.Text = "한국어";
            btnLangKorean.UseVisualStyleBackColor = false;
            btnLangKorean.Click += btnLangKorean_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Khaki;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(456, 495);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 34;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnCallStaff
            // 
            btnCallStaff.BackColor = Color.DarkOrange;
            btnCallStaff.FlatStyle = FlatStyle.Flat;
            btnCallStaff.Location = new Point(65, 516);
            btnCallStaff.Name = "btnCallStaff";
            btnCallStaff.Size = new Size(75, 23);
            btnCallStaff.TabIndex = 33;
            btnCallStaff.Text = "직원 호출";
            btnCallStaff.UseVisualStyleBackColor = false;
            btnCallStaff.Click += btnCallStaff_Click;
            // 
            // btnToss
            // 
            btnToss.FlatAppearance.BorderSize = 0;
            btnToss.FlatStyle = FlatStyle.Flat;
            btnToss.Image = Properties.Resources.토스1;
            btnToss.Location = new Point(634, 356);
            btnToss.Name = "btnToss";
            btnToss.Size = new Size(200, 100);
            btnToss.TabIndex = 32;
            btnToss.UseVisualStyleBackColor = true;
            btnToss.Click += btnToss_Click;
            // 
            // btnPayco
            // 
            btnPayco.BackgroundImage = Properties.Resources.페이코;
            btnPayco.BackgroundImageLayout = ImageLayout.Zoom;
            btnPayco.FlatAppearance.BorderSize = 0;
            btnPayco.FlatStyle = FlatStyle.Flat;
            btnPayco.Location = new Point(400, 356);
            btnPayco.Name = "btnPayco";
            btnPayco.Size = new Size(200, 100);
            btnPayco.TabIndex = 32;
            btnPayco.UseVisualStyleBackColor = true;
            btnPayco.Click += btnPayco_Click;
            // 
            // btnNaverPay
            // 
            btnNaverPay.BackgroundImage = Properties.Resources.네이버페이;
            btnNaverPay.BackgroundImageLayout = ImageLayout.Zoom;
            btnNaverPay.FlatAppearance.BorderSize = 0;
            btnNaverPay.FlatStyle = FlatStyle.Flat;
            btnNaverPay.Image = Properties.Resources.네이버페이;
            btnNaverPay.Location = new Point(162, 356);
            btnNaverPay.Name = "btnNaverPay";
            btnNaverPay.Size = new Size(200, 100);
            btnNaverPay.TabIndex = 32;
            btnNaverPay.UseVisualStyleBackColor = true;
            btnNaverPay.Click += btnNaverPay_Click;
            // 
            // btnSamsung
            // 
            btnSamsung.BackgroundImage = Properties.Resources.삼성페이;
            btnSamsung.BackgroundImageLayout = ImageLayout.Zoom;
            btnSamsung.FlatAppearance.BorderSize = 0;
            btnSamsung.FlatStyle = FlatStyle.Flat;
            btnSamsung.Location = new Point(634, 213);
            btnSamsung.Name = "btnSamsung";
            btnSamsung.Size = new Size(200, 100);
            btnSamsung.TabIndex = 32;
            btnSamsung.UseVisualStyleBackColor = true;
            btnSamsung.Click += btnSamsung_Click;
            // 
            // btnKakaoPay
            // 
            btnKakaoPay.FlatAppearance.BorderSize = 0;
            btnKakaoPay.FlatStyle = FlatStyle.Flat;
            btnKakaoPay.Image = Properties.Resources.카카오페이;
            btnKakaoPay.Location = new Point(400, 213);
            btnKakaoPay.Name = "btnKakaoPay";
            btnKakaoPay.Size = new Size(200, 100);
            btnKakaoPay.TabIndex = 32;
            btnKakaoPay.UseVisualStyleBackColor = true;
            btnKakaoPay.Click += btnKakaoPay_Click;
            // 
            // btnCard
            // 
            btnCard.BackgroundImage = Properties.Resources.ChatGPT_Image_2025년_7월_31일_오후_06_39_011;
            btnCard.BackgroundImageLayout = ImageLayout.Zoom;
            btnCard.FlatAppearance.BorderSize = 0;
            btnCard.FlatStyle = FlatStyle.Flat;
            btnCard.Location = new Point(162, 213);
            btnCard.Name = "btnCard";
            btnCard.Size = new Size(200, 100);
            btnCard.TabIndex = 32;
            btnCard.UseVisualStyleBackColor = true;
            btnCard.Click += btnCard_Click;
            // 
            // lblStaff
            // 
            lblStaff.AutoSize = true;
            lblStaff.Location = new Point(146, 520);
            lblStaff.Name = "lblStaff";
            lblStaff.Size = new Size(190, 15);
            lblStaff.TabIndex = 31;
            lblStaff.Text = "현금 결제는 직원을 호출해주세요.";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblAmount.Location = new Point(421, 162);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(134, 21);
            lblAmount.TabIndex = 31;
            lblAmount.Text = "총 결제 금액 : 원";
            // 
            // Pay
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelPay);
            Name = "Pay";
            Size = new Size(991, 615);
            panelPay.ResumeLayout(false);
            panelPay.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblPay;
        private Panel panelPay;
        private Button btnCard;
        private Label lblAmount;
        private Button btnPayco;
        private Button btnNaverPay;
        private Button btnKakaoPay;
        private Button btnCallStaff;
        private Label lblStaff;
        private Button btnCancel;
        private Button btnToss;
        private Button btnSamsung;
        private Button btnLangJapanese;
        private Button btnLangChinese;
        private Button btnLangEnglish;
        private Button btnLangKorean;
    }
}
