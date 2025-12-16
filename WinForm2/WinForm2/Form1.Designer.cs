namespace WinForm2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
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
            panelMain.Size = new Size(800, 631);
            panelMain.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe Script", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(294, 87);
            label2.Name = "label2";
            label2.Size = new Size(220, 53);
            label2.TabIndex = 11;
            label2.Text = "Moble Hotel";
            label2.Click += label2_Click;
            // 
            // btnCallStaff
            // 
            btnCallStaff.Location = new Point(12, 596);
            btnCallStaff.Name = "btnCallStaff";
            btnCallStaff.Size = new Size(75, 23);
            btnCallStaff.TabIndex = 10;
            btnCallStaff.Text = "직원호출";
            btnCallStaff.UseVisualStyleBackColor = true;
            btnCallStaff.Click += btnCallStaff_Click_1;
            // 
            // btnLangJapanese
            // 
            btnLangJapanese.Location = new Point(713, 596);
            btnLangJapanese.Name = "btnLangJapanese";
            btnLangJapanese.Size = new Size(75, 23);
            btnLangJapanese.TabIndex = 6;
            btnLangJapanese.Text = "日本語";
            btnLangJapanese.UseVisualStyleBackColor = true;
            btnLangJapanese.Click += btnLangJapanese_Click_1;
            // 
            // btnLangChinese
            // 
            btnLangChinese.Location = new Point(632, 596);
            btnLangChinese.Name = "btnLangChinese";
            btnLangChinese.Size = new Size(75, 23);
            btnLangChinese.TabIndex = 7;
            btnLangChinese.Text = "中文";
            btnLangChinese.UseVisualStyleBackColor = true;
            btnLangChinese.Click += btnLangChinese_Click_1;
            // 
            // btnLangEnglish
            // 
            btnLangEnglish.Location = new Point(551, 596);
            btnLangEnglish.Name = "btnLangEnglish";
            btnLangEnglish.Size = new Size(75, 23);
            btnLangEnglish.TabIndex = 8;
            btnLangEnglish.Text = "English";
            btnLangEnglish.UseVisualStyleBackColor = true;
            btnLangEnglish.Click += btnLangEnglish_Click_1;
            // 
            // btnLangKorean
            // 
            btnLangKorean.Location = new Point(470, 596);
            btnLangKorean.Name = "btnLangKorean";
            btnLangKorean.Size = new Size(75, 23);
            btnLangKorean.TabIndex = 9;
            btnLangKorean.Text = "한국어";
            btnLangKorean.UseVisualStyleBackColor = true;
            btnLangKorean.Click += btnLangKorean_Click_1;
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = SystemColors.ControlLight;
            btnCheckIn.FlatAppearance.MouseOverBackColor = SystemColors.ControlLight;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Location = new Point(470, 283);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(192, 68);
            btnCheckIn.TabIndex = 4;
            btnCheckIn.Text = "체크인";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click_1;
            // 
            // btnReservation
            // 
            btnReservation.BackColor = SystemColors.ControlLight;
            btnReservation.FlatAppearance.MouseOverBackColor = SystemColors.ControlLight;
            btnReservation.FlatStyle = FlatStyle.Flat;
            btnReservation.Location = new Point(140, 283);
            btnReservation.Name = "btnReservation";
            btnReservation.Size = new Size(192, 68);
            btnReservation.TabIndex = 5;
            btnReservation.Text = "예약하기";
            btnReservation.UseVisualStyleBackColor = false;
            btnReservation.Click += btnReservation_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 631);
            Controls.Add(panelMain);
            Name = "Form1";
            Text = "Form1";
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnReserve;
        private Button btnCheckIn;
        private Button btnLangKorean;
        private Button btnLangEnglish;
        private Button btnLangChinese;
        private Button btnLangJapanese;
        private Label label1;
        private Panel panelMain;
        private Label label2;
        private Button btnCallStaff;

        private Button button6;
        private Button btnReservation;

    }
}
