namespace Hotel_kiosk
{
    partial class FormReservation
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
            label1 = new Label();
            label2 = new Label();
            cmbRoomType = new ComboBox();
            chkNinSmoking = new CheckBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lbTotalGuests = new Label();
            nudAdult = new NumericUpDown();
            nudChild = new NumericUpDown();
            label8 = new Label();
            label9 = new Label();
            groupBox1 = new GroupBox();
            rdOceanView = new RadioButton();
            rdCityView = new RadioButton();
            btnSubmit = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAdult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudChild).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Script", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(180, 30);
            label1.Name = "label1";
            label1.Size = new Size(151, 53);
            label1.TabIndex = 4;
            label1.Text = "예약하기";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(144, 112);
            label2.Name = "label2";
            label2.Size = new Size(143, 16);
            label2.TabIndex = 5;
            label2.Text = "▷ 객실 타입 선택";
            // 
            // cmbRoomType
            // 
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Items.AddRange(new object[] { "싱글", "더블", "트윈", "디럭시", "스위트", "패밀리" });
            cmbRoomType.Location = new Point(167, 137);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(121, 23);
            cmbRoomType.TabIndex = 6;
            // 
            // chkNinSmoking
            // 
            chkNinSmoking.AutoSize = true;
            chkNinSmoking.Location = new Point(167, 369);
            chkNinSmoking.Name = "chkNinSmoking";
            chkNinSmoking.Size = new Size(78, 19);
            chkNinSmoking.TabIndex = 7;
            chkNinSmoking.Text = "금연 객실";
            chkNinSmoking.UseVisualStyleBackColor = true;
            chkNinSmoking.CheckedChanged += chkNinSmoking_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(148, 186);
            label3.Name = "label3";
            label3.Size = new Size(103, 16);
            label3.TabIndex = 5;
            label3.Text = "▷ 인원 선택";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("돋움체", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(180, 225);
            label4.Name = "label4";
            label4.Size = new Size(29, 12);
            label4.TabIndex = 5;
            label4.Text = "성인";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("돋움체", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(180, 256);
            label5.Name = "label5";
            label5.Size = new Size(29, 12);
            label5.TabIndex = 5;
            label5.Text = "아동";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(167, 279);
            label6.Name = "label6";
            label6.Size = new Size(63, 16);
            label6.TabIndex = 5;
            label6.Text = "총 인원";
            // 
            // lbTotalGuests
            // 
            lbTotalGuests.AutoSize = true;
            lbTotalGuests.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lbTotalGuests.Location = new Point(236, 279);
            lbTotalGuests.Name = "lbTotalGuests";
            lbTotalGuests.Size = new Size(15, 16);
            lbTotalGuests.TabIndex = 5;
            lbTotalGuests.Text = "0";
            // 
            // nudAdult
            // 
            nudAdult.Location = new Point(246, 214);
            nudAdult.Name = "nudAdult";
            nudAdult.Size = new Size(120, 23);
            nudAdult.TabIndex = 8;
            nudAdult.ValueChanged += nudAdult_ValueChanged;
            // 
            // nudChild
            // 
            nudChild.Location = new Point(246, 245);
            nudChild.Name = "nudChild";
            nudChild.Size = new Size(120, 23);
            nudChild.TabIndex = 8;
            nudChild.ValueChanged += nudChild_ValueChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(148, 333);
            label8.Name = "label8";
            label8.Size = new Size(103, 16);
            label8.TabIndex = 5;
            label8.Text = "▷ 금연 여부";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("돋움체", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(144, 407);
            label9.Name = "label9";
            label9.Size = new Size(127, 16);
            label9.TabIndex = 5;
            label9.Text = "▷ 객실 뷰 선택";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdOceanView);
            groupBox1.Controls.Add(rdCityView);
            groupBox1.Location = new Point(163, 426);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(178, 79);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            // 
            // rdOceanView
            // 
            rdOceanView.AutoSize = true;
            rdOceanView.Location = new Point(98, 33);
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
            // btnSubmit
            // 
            btnSubmit.Location = new Point(148, 534);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(75, 23);
            btnSubmit.TabIndex = 10;
            btnSubmit.Text = "확인";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(295, 535);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormReservation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 587);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(groupBox1);
            Controls.Add(nudChild);
            Controls.Add(nudAdult);
            Controls.Add(chkNinSmoking);
            Controls.Add(cmbRoomType);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lbTotalGuests);
            Controls.Add(label6);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormReservation";
            Text = "FormReservation";
            ((System.ComponentModel.ISupportInitialize)nudAdult).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudChild).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cmbRoomType;
        private CheckBox chkNinSmoking;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lbTotalGuests;
        private NumericUpDown nudAdult;
        private NumericUpDown nudChild;
        private Label label8;
        private Label label9;
        private GroupBox groupBox1;
        private RadioButton rdOceanView;
        private RadioButton rdCityView;
        private Button btnSubmit;
        private Button btnCancel;
    }
}