namespace Hotel_kiosk
{
    partial class UserControlMain1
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
            btnCancel = new Button();
            btnSubmit = new Button();
            groupBox1 = new GroupBox();
            rdOceanView = new RadioButton();
            rdCityView = new RadioButton();
            nudChild = new NumericUpDown();
            nudAdult = new NumericUpDown();
            chkNinSmoking = new CheckBox();
            cmbRoomType = new ComboBox();
            lblChild = new Label();
            lblAdult = new Label();
            lbTotalGuests = new Label();
            lblView = new Label();
            lblSmoking = new Label();
            lblPeople = new Label();
            lblRoomType = new Label();
            lblReservatiion = new Label();
            lblName = new Label();
            lblNumber = new Label();
            tbName = new TextBox();
            tbNumber = new TextBox();
            panelReservation = new Panel();
            btnCallStaff = new Button();
            btnLangJapanese = new Button();
            btnLangChinese = new Button();
            btnLangEnglish = new Button();
            btnLangKorean = new Button();
            mcCheckOut = new MonthCalendar();
            mcCheckIn = new MonthCalendar();
            tbCheckOut = new TextBox();
            tbCheckIn = new TextBox();
            lblCheckOut = new Label();
            lblCheckIn = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudChild).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAdult).BeginInit();
            panelReservation.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Khaki;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.DarkKhaki;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(287, 468);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 43;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.Khaki;
            btnSubmit.FlatAppearance.MouseOverBackColor = Color.DarkKhaki;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Location = new Point(624, 468);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(90, 30);
            btnSubmit.TabIndex = 42;
            btnSubmit.Text = "확인";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdOceanView);
            groupBox1.Controls.Add(rdCityView);
            groupBox1.Location = new Point(727, 271);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(155, 133);
            groupBox1.TabIndex = 41;
            groupBox1.TabStop = false;
            // 
            // rdOceanView
            // 
            rdOceanView.AutoSize = true;
            rdOceanView.Location = new Point(13, 83);
            rdOceanView.Name = "rdOceanView";
            rdOceanView.Size = new Size(61, 19);
            rdOceanView.TabIndex = 1;
            rdOceanView.TabStop = true;
            rdOceanView.Text = "오션뷰";
            rdOceanView.UseVisualStyleBackColor = true;
            rdOceanView.CheckedChanged += rdOceanView_CheckedChanged;
            // 
            // rdCityView
            // 
            rdCityView.AutoSize = true;
            rdCityView.Location = new Point(13, 33);
            rdCityView.Name = "rdCityView";
            rdCityView.Size = new Size(61, 19);
            rdCityView.TabIndex = 0;
            rdCityView.TabStop = true;
            rdCityView.Text = "시티뷰";
            rdCityView.UseVisualStyleBackColor = true;
            rdCityView.CheckedChanged += rdCityView_CheckedChanged;
            // 
            // nudChild
            // 
            nudChild.Location = new Point(234, 366);
            nudChild.Name = "nudChild";
            nudChild.Size = new Size(120, 23);
            nudChild.TabIndex = 39;
            nudChild.ValueChanged += nudChild_ValueChanged;
            // 
            // nudAdult
            // 
            nudAdult.Location = new Point(234, 335);
            nudAdult.Name = "nudAdult";
            nudAdult.Size = new Size(120, 23);
            nudAdult.TabIndex = 40;
            nudAdult.ValueChanged += nudAdult_ValueChanged;
            // 
            // chkNinSmoking
            // 
            chkNinSmoking.AutoSize = true;
            chkNinSmoking.Location = new Point(727, 207);
            chkNinSmoking.Name = "chkNinSmoking";
            chkNinSmoking.Size = new Size(78, 19);
            chkNinSmoking.TabIndex = 38;
            chkNinSmoking.Text = "금연 객실";
            chkNinSmoking.UseVisualStyleBackColor = true;
            chkNinSmoking.CheckedChanged += chkNinSmoking_CheckedChanged;
            // 
            // cmbRoomType
            // 
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Items.AddRange(new object[] { "싱글(Single)", "더블(Double)", "트윈(Twin)", "디럭스(Deluex)", "스위트(Suite)", "패밀리(Family)" });
            cmbRoomType.Location = new Point(546, 304);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(121, 23);
            cmbRoomType.TabIndex = 37;
            // 
            // lblChild
            // 
            lblChild.AutoSize = true;
            lblChild.Font = new Font("돋움체", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblChild.Location = new Point(158, 370);
            lblChild.Name = "lblChild";
            lblChild.Size = new Size(29, 12);
            lblChild.TabIndex = 29;
            lblChild.Text = "아동";
            // 
            // lblAdult
            // 
            lblAdult.AutoSize = true;
            lblAdult.Font = new Font("돋움체", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblAdult.Location = new Point(158, 339);
            lblAdult.Name = "lblAdult";
            lblAdult.Size = new Size(29, 12);
            lblAdult.TabIndex = 30;
            lblAdult.Text = "성인";
            // 
            // lbTotalGuests
            // 
            lbTotalGuests.AutoSize = true;
            lbTotalGuests.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lbTotalGuests.Location = new Point(144, 412);
            lbTotalGuests.Name = "lbTotalGuests";
            lbTotalGuests.Size = new Size(95, 16);
            lbTotalGuests.TabIndex = 31;
            lbTotalGuests.Text = "총 인원 : 0";
            // 
            // lblView
            // 
            lblView.AutoSize = true;
            lblView.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblView.Location = new Point(708, 252);
            lblView.Name = "lblView";
            lblView.Size = new Size(127, 16);
            lblView.TabIndex = 33;
            lblView.Text = "▷ 객실 뷰 선택";
            // 
            // lblSmoking
            // 
            lblSmoking.AutoSize = true;
            lblSmoking.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblSmoking.Location = new Point(708, 171);
            lblSmoking.Name = "lblSmoking";
            lblSmoking.Size = new Size(103, 16);
            lblSmoking.TabIndex = 34;
            lblSmoking.Text = "▷ 금연 여부";
            // 
            // lblPeople
            // 
            lblPeople.AutoSize = true;
            lblPeople.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblPeople.Location = new Point(121, 300);
            lblPeople.Name = "lblPeople";
            lblPeople.Size = new Size(103, 16);
            lblPeople.TabIndex = 35;
            lblPeople.Text = "▷ 인원 선택";
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblRoomType.Location = new Point(381, 305);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(143, 16);
            lblRoomType.TabIndex = 36;
            lblRoomType.Text = "▷ 객실 타입 선택";
            // 
            // lblReservatiion
            // 
            lblReservatiion.AutoSize = true;
            lblReservatiion.Font = new Font("맑은 고딕", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblReservatiion.Location = new Point(405, 71);
            lblReservatiion.Name = "lblReservatiion";
            lblReservatiion.Size = new Size(170, 50);
            lblReservatiion.TabIndex = 28;
            lblReservatiion.Text = "예약하기";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblName.Location = new Point(121, 171);
            lblName.Name = "lblName";
            lblName.Size = new Size(63, 16);
            lblName.TabIndex = 36;
            lblName.Text = "▷ 이름";
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblNumber.Location = new Point(121, 233);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(95, 16);
            lblNumber.TabIndex = 36;
            lblNumber.Text = "▷ 전화번호";
            // 
            // tbName
            // 
            tbName.Location = new Point(234, 171);
            tbName.Name = "tbName";
            tbName.Size = new Size(100, 23);
            tbName.TabIndex = 44;
            // 
            // tbNumber
            // 
            tbNumber.Location = new Point(234, 231);
            tbNumber.Name = "tbNumber";
            tbNumber.Size = new Size(100, 23);
            tbNumber.TabIndex = 44;
            // 
            // panelReservation
            // 
            panelReservation.BackColor = Color.Ivory;
            panelReservation.Controls.Add(btnCallStaff);
            panelReservation.Controls.Add(btnLangJapanese);
            panelReservation.Controls.Add(btnLangChinese);
            panelReservation.Controls.Add(btnLangEnglish);
            panelReservation.Controls.Add(btnLangKorean);
            panelReservation.Controls.Add(mcCheckOut);
            panelReservation.Controls.Add(mcCheckIn);
            panelReservation.Controls.Add(tbCheckOut);
            panelReservation.Controls.Add(tbCheckIn);
            panelReservation.Controls.Add(btnCancel);
            panelReservation.Controls.Add(tbNumber);
            panelReservation.Controls.Add(lblReservatiion);
            panelReservation.Controls.Add(tbName);
            panelReservation.Controls.Add(lblCheckOut);
            panelReservation.Controls.Add(lblCheckIn);
            panelReservation.Controls.Add(lblRoomType);
            panelReservation.Controls.Add(lblName);
            panelReservation.Controls.Add(btnSubmit);
            panelReservation.Controls.Add(lblNumber);
            panelReservation.Controls.Add(groupBox1);
            panelReservation.Controls.Add(lblPeople);
            panelReservation.Controls.Add(nudChild);
            panelReservation.Controls.Add(lblSmoking);
            panelReservation.Controls.Add(nudAdult);
            panelReservation.Controls.Add(lblView);
            panelReservation.Controls.Add(chkNinSmoking);
            panelReservation.Controls.Add(cmbRoomType);
            panelReservation.Controls.Add(lbTotalGuests);
            panelReservation.Controls.Add(lblChild);
            panelReservation.Controls.Add(lblAdult);
            panelReservation.Location = new Point(0, 0);
            panelReservation.Name = "panelReservation";
            panelReservation.Size = new Size(991, 615);
            panelReservation.TabIndex = 45;
            // 
            // btnCallStaff
            // 
            btnCallStaff.BackColor = Color.DarkOrange;
            btnCallStaff.FlatStyle = FlatStyle.Flat;
            btnCallStaff.Location = new Point(49, 528);
            btnCallStaff.Name = "btnCallStaff";
            btnCallStaff.Size = new Size(75, 23);
            btnCallStaff.TabIndex = 51;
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
            btnLangJapanese.TabIndex = 47;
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
            btnLangChinese.TabIndex = 48;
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
            btnLangEnglish.TabIndex = 49;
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
            btnLangKorean.TabIndex = 50;
            btnLangKorean.Text = "한국어";
            btnLangKorean.UseVisualStyleBackColor = false;
            btnLangKorean.Click += btnLangKorean_Click;
            // 
            // mcCheckOut
            // 
            mcCheckOut.Location = new Point(546, 252);
            mcCheckOut.Name = "mcCheckOut";
            mcCheckOut.TabIndex = 45;
            mcCheckOut.Visible = false;
            mcCheckOut.DateSelected += mcCheckOut_DateSelected;
            mcCheckOut.Leave += mcCheckOut_Leave;
            // 
            // mcCheckIn
            // 
            mcCheckIn.Location = new Point(546, 189);
            mcCheckIn.Name = "mcCheckIn";
            mcCheckIn.TabIndex = 45;
            mcCheckIn.Visible = false;
            mcCheckIn.DateSelected += mcCheckIn_DateSelected;
            mcCheckIn.Leave += mcCheckIn_Leave;
            // 
            // tbCheckOut
            // 
            tbCheckOut.Location = new Point(546, 231);
            tbCheckOut.Name = "tbCheckOut";
            tbCheckOut.Size = new Size(100, 23);
            tbCheckOut.TabIndex = 46;
            tbCheckOut.Click += tbCheckOut_Click;
            // 
            // tbCheckIn
            // 
            tbCheckIn.Location = new Point(546, 171);
            tbCheckIn.Name = "tbCheckIn";
            tbCheckIn.Size = new Size(100, 23);
            tbCheckIn.TabIndex = 46;
            tbCheckIn.Click += tbCheckIn_Click;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblCheckOut.Location = new Point(381, 232);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(135, 16);
            lblCheckOut.TabIndex = 36;
            lblCheckOut.Text = "▷ 체크아웃 날짜";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblCheckIn.Location = new Point(381, 170);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(119, 16);
            lblCheckIn.TabIndex = 36;
            lblCheckIn.Text = "▷ 체크인 날짜";
            // 
            // UserControlMain1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelReservation);
            Name = "UserControlMain1";
            Size = new Size(991, 615);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudChild).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAdult).EndInit();
            panelReservation.ResumeLayout(false);
            panelReservation.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCancel;
        private Button btnSubmit;
        private GroupBox groupBox1;
        private RadioButton rdOceanView;
        private RadioButton rdCityView;
        private NumericUpDown nudChild;
        private NumericUpDown nudAdult;
        private CheckBox chkNinSmoking;
        private ComboBox cmbRoomType;
        private Label lblChild;
        private Label lblAdult;
        private Label lbTotalGuests;
        private Label lblView;
        private Label lblSmoking;
        private Label lblPeople;
        private Label lblRoomType;
        private Label lblReservatiion;
        private Label lblName;
        private Label lblNumber;
        private TextBox tbName;
        private TextBox tbNumber;
        private Panel panelReservation;
        private Label lblCheckOut;
        private Label lblCheckIn;
        private MonthCalendar mcCheckIn;
        private TextBox tbCheckOut;
        private TextBox tbCheckIn;
        private MonthCalendar mcCheckOut;
        private Button btnLangJapanese;
        private Button btnLangChinese;
        private Button btnLangEnglish;
        private Button btnLangKorean;
        private Button btnCallStaff;
    }
}
