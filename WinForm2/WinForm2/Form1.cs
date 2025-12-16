using Hotel_kiosk;

namespace WinForm2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            var main = new Hotel_Main();
            main.Dock = DockStyle.Fill;
            panelMain.Controls.Add(main);
        }

        public Panel MainPanel => panelMain;








        //private void ShowUserControl(UserControl control)
        //{
        //    panelMain.Controls.Clear();

        //    control.Dock = DockStyle.Fill;
        //    panelMain.Controls.Add(control);
        //}

        private void btnReservation_Click(object sender, EventArgs e)
        {
            //ShowUserControl(new UserControlMain1());

        }

        private void btnCheckIn_Click_1(object sender, EventArgs e)
        {
            //FormCheckIn checkInForm = new FormCheckIn();
            //checkInForm.ShowDialog();
            //ShowUserControl(new UserControlCheckIn());
        }

        private void btnCallStaff_Click_1(object sender, EventArgs e)
        {
            //MessageBox.Show("직원을 호출했습니다.\n잠시만 기다려 주세요.");
        }

        //private void SetLanguage(string lang)
        //{
        //    switch (lang)
        //    {
        //        case "ko":
        //            btnReservation.Text = "예약하기";
        //            btnCheckIn.Text = "체크인";
        //            btnCallStaff.Text = "직원 호출";
        //            break;
        //        case "en":
        //            btnReservation.Text = "Reserve";
        //            btnCheckIn.Text = "Check-In";
        //            btnCallStaff.Text = "Call Staff";
        //            break;
        //        case "zh":
        //            btnReservation.Text = "预订";
        //            btnCheckIn.Text = "入住";
        //            btnCallStaff.Text = "呼叫工作人员";
        //            break;
        //        case "ja":
        //            btnReservation  .Text = "予約";
        //            btnCheckIn.Text = "チェックイン";
        //            btnCallStaff.Text = "スタッフ呼出";
        //            break;
        //    }
        //}

        private void btnLangKorean_Click_1(object sender, EventArgs e)
        {
            //SetLanguage("ko");
        }

        private void btnLangEnglish_Click_1(object sender, EventArgs e)
        {
            //SetLanguage("en");
        }

        private void btnLangChinese_Click_1(object sender, EventArgs e)
        {
            //SetLanguage("zh");
        }

        private void btnLangJapanese_Click_1(object sender, EventArgs e)
        {
            //SetLanguage("ja");
        }

        //private void LoadReservationScreen()
        //{
        //    panelMain.Controls.Clear();
        //    UserControlMain1 res = new UserControlMain1();
        //    res.Dock = DockStyle.Fill;

        //    // 취소 버튼 눌렀을 때 메인화면으로 돌아가게
        //    res.OnBackToMain += LoadMainScreen;

        //    panelMain.Controls.Add(res);
        //    //panelMain.Controls.Clear();

        //    //var reservation = new UserControlReservation();
        //    //reservation.Dock = DockStyle.Fill;

        //    //// 여기서만 이벤트 연결!
        //    //reservation.OnBackToMain += LoadMainScreen;

        //    //panelMain.Controls.Add(reservation);
        //}
        //private void LoadMainScreen()
        //{
        //    panelMain.Controls.Clear();
        //    UserControlMain1 main = new UserControlMain1();
        //    main.Dock = DockStyle.Fill;

        //    // 다시 예약 화면으로 갈 수 있게 이벤트 연결
        //    main.OnReserveClicked += LoadReservationScreen;

        //    panelMain.Controls.Add(main);
        //    //panelMain.Controls.Clear();

        //    //var main = new UserControlMain1();
        //    //main.Dock = DockStyle.Fill;

        //    //main.OnReserveClicked += LoadReservationScreen;

        //    //panelMain.Controls.Add(main);
        //}

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
