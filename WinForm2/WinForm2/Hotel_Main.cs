using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForm2;

namespace Hotel_kiosk
{
    public partial class Hotel_Main : UserControl
    {
        public Hotel_Main()
        {
            InitializeComponent();
            SetLanguage(Language.CurrentLanguage); // 초기 언어 설정
            Language.LanguageChanged += SetLanguage; // 언어 변경 시 호출될 메서드 연결
            //ApplyLanguage();
        }

        private void ShowUserControl(UserControl control)
        {
            var parentForm = this.FindForm() as Form2;

            panelMain.Controls.Clear();

            control.Dock = DockStyle.Fill;
            panelMain.Controls.Add(control);
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UserControlMain1());
            Language.SetLanguage("ko");
            //ApplyLanguageToAllScreens();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UserControlCheckIn());
        }

        private void btnCallStaff_Click(object sender, EventArgs e)
        {
            string lang = Language.CurrentLanguage;

            if (lang == "ko")
                MessageBox.Show("직원을 호출했습니다.\n잠시만 기다려 주세요.");
            else if (lang == "en")
                MessageBox.Show("Staff has been called.\nPlease wait a moment.");
            else if (lang == "zh")
                MessageBox.Show("已呼叫工作人员。\n请稍等。");
            else if (lang == "ja")
                MessageBox.Show("スタッフを呼び出しました。\nしばらくお待ちください。");
        }
        private void SetLanguage(string lang)
        {
            switch (lang)
            {
                case "ko":
                    btnReservation.Text = "예약하기";
                    btnCheckIn.Text = "체크인";
                    btnCallStaff.Text = "직원 호출";
                    break;
                case "en":
                    btnReservation.Text = "Reserve";
                    btnCheckIn.Text = "Check-In";
                    btnCallStaff.Text = "Call Staff";
                    break;
                case "zh":
                    btnReservation.Text = "预订";
                    btnCheckIn.Text = "入住";
                    btnCallStaff.Text = "呼叫工作人员";
                    break;
                case "ja":
                    btnReservation.Text = "予約";
                    btnCheckIn.Text = "チェックイン";
                    btnCallStaff.Text = "スタッフ呼出";
                    break;
            }
        }

        //private void ApplyLanguageToAllScreens()
        //{
        //    btnReservation.Text = Language.GetText("Submit");
        //    btnCheckIn.Text = Language.GetText("CheckIn");
        //    //lblName.Text = Language.GetText("Name");
        //    //lblPhone.Text = Language.GetText("PhoneNumber");
        //    //lblRoomType.Text = Language.GetText("RoomType");
        //    //lblView.Text = Language.GetText("View");
        //}

        private void btnLangKorean_Click(object sender, EventArgs e)
        {
            Language.SetLanguage("ko");
            //ApplyLanguage();
        }

        private void btnLangEnglish_Click(object sender, EventArgs e)
        {
            LanguageManager.SetLanguage("en");
            Language.SetLanguage("en");
        }

        private void btnLangChinese_Click(object sender, EventArgs e)
        {
            Language.SetLanguage("zh");
            //ApplyLanguage();
        }

        private void btnLangJapanese_Click(object sender, EventArgs e)
        {
            Language.SetLanguage("ja");
            //ApplyLanguage();
        }
    }
}
