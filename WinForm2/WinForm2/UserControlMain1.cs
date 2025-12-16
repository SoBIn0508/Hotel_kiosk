using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Hotel_kiosk;

namespace Hotel_kiosk
{
    public partial class UserControlMain1 : UserControl
    {
        public event Action OnBackToMain;
        public event Action OnReserveClicked;
        public UserControlMain1()
        {
            InitializeComponent();
            UpdateTotalGuests();
            SetLanguage(Language.CurrentLanguage); // 초기 언어 설정
            Language.LanguageChanged += SetLanguage;
        }
        private void ShowUserControl(UserControl control)
        {
            panelReservation.Controls.Clear();

            control.Dock = DockStyle.Fill;
            panelReservation.Controls.Add(control);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ShowUserControl(new Hotel_Main());
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string lang = Language.CurrentLanguage;

            if (string.IsNullOrWhiteSpace(tbName.Text) || string.IsNullOrWhiteSpace(tbNumber.Text))
            {
                if (lang == "ko")
                    MessageBox.Show("이름과 전화번호를 입력해주세요.");
                else if (lang == "en")
                    MessageBox.Show("Please enter your name and phone number.");
                else if (lang == "zh")
                    MessageBox.Show("请输入姓名和电话号码。");
                else if (lang == "ja")
                    MessageBox.Show("名前と電話番号を入力してください。");
                return;
            }

            if (cmbRoomType.SelectedIndex == -1)
            {
                if (lang == "ko")
                    MessageBox.Show("객실 유형을 선택해주세요.");
                else if (lang == "en")
                    MessageBox.Show("Please select a room type.");
                else if (lang == "zh")
                    MessageBox.Show("请选择房间类型。");
                else if (lang == "ja")
                    MessageBox.Show("部屋タイプを選択してください。");
                return;
            }

            int adult = (int)nudAdult.Value;
            int child = (int)nudChild.Value;
            int total = adult + child;

            if (total == 0)
            {
                if (lang == "ko")
                    MessageBox.Show("인원을 선택해주세요.");
                else if (lang == "en")
                    MessageBox.Show("Please select the number of guests.");
                else if (lang == "zh")
                    MessageBox.Show("请选择入住人数。");
                else if (lang == "ja")
                    MessageBox.Show("人数を選択してください。");
                return;
            }

            if (!rdCityView.Checked && !rdOceanView.Checked)
            {
                if (lang == "ko")
                    MessageBox.Show("객실 뷰를 선택해주세요.");
                else if (lang == "en")
                    MessageBox.Show("Please select a room view.");
                else if (lang == "zh")
                    MessageBox.Show("请选择房间景观。");
                else if (lang == "ja")
                    MessageBox.Show("景色を選択してください。");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbCheckIn.Text) || string.IsNullOrWhiteSpace(tbCheckOut.Text))
            {

                if (lang == "ko")
                    MessageBox.Show("체크인 날짜와 체크아웃 날짜를 입력해주세요.", "날짜 누락");
                else if (lang == "en")
                    MessageBox.Show("Please enter both check-in and check-out dates.", "Missing Dates");
                else if (lang == "zh")
                    MessageBox.Show("请输入入住和退房日期。", "缺少日期");
                else if (lang == "ja")
                    MessageBox.Show("チェックイン日とチェックアウト日を入力してください。", "日付がありません");

                return;
            }

            DateTime checkIn = DateTime.Parse(tbCheckIn.Text);
            DateTime checkOut = DateTime.Parse(tbCheckOut.Text);

            // 체크인 날짜가 체크아웃보다 같거나 이후인 경우
            if (checkIn >= checkOut)
            {
                if (lang == "ko")
                    MessageBox.Show("체크인 날짜와 체크아웃 날짜가 같거나 올바르지 않습니다.\n다시 선택해주세요.", "날짜 오류");
                else if (lang == "en")
                    MessageBox.Show("Check-in and check-out dates are the same or invalid.\nPlease select valid dates.", "Date Error");
                else if (lang == "zh")
                    MessageBox.Show("入住和退房日期相同或无效。\n请重新选择。", "日期错误");
                else if (lang == "ja")
                    MessageBox.Show("チェックイン日とチェックアウト日が同じ、または無効です。\n再度選択してください。", "日付エラー");

                return;
            }

            string roomType = cmbRoomType.SelectedItem.ToString();
            bool nonSmoking = chkNinSmoking.Checked;

            string viewRaw = rdOceanView.Checked ? "Ocean" : "City";

            string viewTranslated = "";

            switch (lang)
            {
                case "ko":
                    viewTranslated = viewTranslated = viewRaw == "Ocean" ? "오션뷰" : "시티뷰";
                    break;
                case "en":
                    viewTranslated = viewTranslated = viewRaw == "Ocean" ? "Ocean View" : "City View";
                    break;
                case "zh":
                    viewTranslated = viewTranslated = viewRaw == "Ocean" ? "海景" : "城市景观";
                    break;
                case "ja":
                    viewTranslated = viewTranslated = viewRaw == "Ocean" ? "オーシャンビュー" : "シティビュー";
                    break;
            }

            var reservation = new Reservation
            {
                GuestName = tbName.Text,
                PhoneNumber = tbNumber.Text,
                RoomType = cmbRoomType.SelectedItem.ToString(),
                AdultCount = (int)nudAdult.Value,
                ChildCount = (int)nudChild.Value,
                NonSmoking = chkNinSmoking.Checked,
                View = viewRaw, // 저장은 내부 코드 용으로 Ocean 또는 City로
                CheckInDate = DateTime.Parse(tbCheckIn.Text),
                CheckOutDate = DateTime.Parse(tbCheckOut.Text)
            };

            string today = DateTime.Now.ToString("yyyyMMdd");
            int countToday = ReservationStore.All.Count(r => r.ReservedAt.Date == DateTime.Today) + 1;
            string serial = countToday.ToString("D4"); // 0001 형식
            reservation.ReservationId = $"{today}-{serial}";

            ShowUserControl(new Pay(reservation));
        }


        private void nudAdult_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalGuests();
        }

        private void nudChild_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalGuests();
        }

        private void chkNinSmoking_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNinSmoking.Checked)
            {
                string lang = Language.CurrentLanguage;
                if (lang == "ko")
                    MessageBox.Show("금연 객실이 선택되었습니다.");
                else if (lang == "en")
                    MessageBox.Show("Non-smoking room selected.");
                else if (lang == "zh")
                    MessageBox.Show("已选择无烟房。");
                else if (lang == "ja")
                    MessageBox.Show("禁煙ルームが選択されました。");
            }
        }

        private void rdCityView_CheckedChanged(object sender, EventArgs e)
        {
            if (rdCityView.Checked)
            {
                string lang = Language.CurrentLanguage;
                if (lang == "ko")
                    MessageBox.Show("시티뷰 객실이 선택되었습니다.");
                else if (lang == "en")
                    MessageBox.Show("City view room selected.");
                else if (lang == "zh")
                    MessageBox.Show("已选择城市景观房。");
                else if (lang == "ja")
                    MessageBox.Show("シティビューの部屋が選択されました。");
            }
        }

        private void rdOceanView_CheckedChanged(object sender, EventArgs e)
        {
            if (rdOceanView.Checked)
            {
                string lang = Language.CurrentLanguage;
                if (lang == "ko")
                    MessageBox.Show("오션뷰 객실이 선택되었습니다.");
                else if (lang == "en")
                    MessageBox.Show("Ocean view room selected.");
                else if (lang == "zh")
                    MessageBox.Show("已选择海景房。");
                else if (lang == "ja")
                    MessageBox.Show("オーシャンビューの部屋が選択されました。");
            }
        }
        private void UpdateTotalGuests()
        {
            int total = (int)nudAdult.Value + (int)nudChild.Value;
            lbTotalGuests.Text = $"총 인원: {total}";
        }

        private void tbCheckIn_Click(object sender, EventArgs e)
        {
            mcCheckIn.Location = new Point(tbCheckIn.Left, tbCheckIn.Bottom);
            mcCheckIn.Visible = true;
            mcCheckIn.BringToFront();
        }

        private void mcCheckIn_DateSelected(object sender, DateRangeEventArgs e)
        {
            tbCheckIn.Text = e.Start.ToShortDateString();
            mcCheckIn.Visible = false;
        }

        private void mcCheckIn_Leave(object sender, EventArgs e)
        {
            mcCheckIn.Visible = false;
        }

        private void tbCheckOut_Click(object sender, EventArgs e)
        {
            mcCheckOut.Visible = true;
            mcCheckOut.BringToFront();
        }

        private void mcCheckOut_DateSelected(object sender, DateRangeEventArgs e)
        {
            tbCheckOut.Text = e.Start.ToShortDateString(); // 또는 e.Start.ToString("yyyy-MM-dd")
            mcCheckOut.Visible = false;
        }

        private void mcCheckOut_Leave(object sender, EventArgs e)
        {
            mcCheckOut.Visible = false;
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
            int total = (int)nudAdult.Value + (int)nudChild.Value;

            switch (lang)
            {

                case "ko":
                    lblReservatiion.Text = "예약하기";
                    lblName.Text = "▷ 이름";
                    lblNumber.Text = "▷ 전화번호";
                    lblRoomType.Text = "▷ 객실 타입";
                    lblPeople.Text = "▷ 인원 선택";
                    lblAdult.Text = "성인";
                    lblChild.Text = "아동";
                    lbTotalGuests.Text = $"총 인원: {total}";
                    lblSmoking.Text = "▷ 금연 여부";
                    chkNinSmoking.Text = "금연 객실";
                    lblView.Text = "▷ 객실 뷰 선택";
                    rdCityView.Text = "시티뷰";
                    rdOceanView.Text = "오션뷰";
                    btnSubmit.Text = "확인";
                    btnCancel.Text = "취소";
                    lblCheckIn.Text = "▷ 체크인 날짜";
                    lblCheckOut.Text = "▷ 체크아웃 날짜";
                    break;

                case "en":
                    lblReservatiion.Text = "Reservation";
                    lblName.Text = "▷ Name";
                    lblNumber.Text = "▷ Phone Number";
                    lblRoomType.Text = "R▷ oom Type";
                    lblPeople.Text = "▷ Select Guests";
                    lblAdult.Text = "Adults";
                    lblChild.Text = "Children";
                    lbTotalGuests.Text = $"Total Guests : {total}";
                    lblSmoking.Text = "▷ Smoking Option";
                    chkNinSmoking.Text = "Non-smoking";
                    lblView.Text = "▷ Room View";
                    rdCityView.Text = "City View";
                    rdOceanView.Text = "Ocean View";
                    btnSubmit.Text = "Submit";
                    btnCancel.Text = "Cancel";
                    lblCheckIn.Text = "▷ Check-In Date";
                    lblCheckOut.Text = "▷ Check-Out Date";
                    break;

                case "zh":
                    lblReservatiion.Text = "预订";
                    lblName.Text = "▷ 姓名";
                    lblNumber.Text = "▷ 电话";
                    lblRoomType.Text = "▷ 房间类型";
                    lblPeople.Text = "▷ 选择人数";
                    lblAdult.Text = "成人";
                    lblChild.Text = "儿童";
                    lbTotalGuests.Text = $"总人数 : {total}";
                    lblSmoking.Text = "▷ 禁烟选项";
                    chkNinSmoking.Text = "禁烟房";
                    lblView.Text = "▷ 景观选择";
                    rdCityView.Text = "城市景观";
                    rdOceanView.Text = "海景";
                    btnSubmit.Text = "确认";
                    btnCancel.Text = "取消";
                    lblCheckIn.Text = "▷ 入住日期";
                    lblCheckOut.Text = "▷ 退房日期";
                    break;

                case "ja":
                    lblReservatiion.Text = "予約";
                    lblName.Text = "▷ 名前";
                    lblNumber.Text = "▷ 電話番号";
                    lblRoomType.Text = "▷ 部屋タイプ";
                    lblPeople.Text = "▷ 人数選択";
                    lblAdult.Text = "大人";
                    lblChild.Text = "子供";
                    lbTotalGuests.Text = $"合計人数 : {total}";
                    lblSmoking.Text = "▷ 禁煙オプション";
                    chkNinSmoking.Text = "禁煙ルーム";
                    lblView.Text = "▷ 部屋の眺め";
                    rdCityView.Text = "シティビュー";
                    rdOceanView.Text = "オーシャンビュー";
                    btnSubmit.Text = "確認";
                    btnCancel.Text = "キャンセル";
                    lblCheckIn.Text = "▷ チェックイン日";
                    lblCheckOut.Text = "▷ チェックアウト日";
                    break;
            }
        }

        private void btnLangKorean_Click(object sender, EventArgs e)
        {
            Language.SetLanguage("ko");
        }

        private void btnLangEnglish_Click(object sender, EventArgs e)
        {
            Language.SetLanguage("en");
        }

        private void btnLangChinese_Click(object sender, EventArgs e)
        {
            Language.SetLanguage("zh");
        }

        private void btnLangJapanese_Click(object sender, EventArgs e)
        {
            Language.SetLanguage("ja");
        }
    }
}
