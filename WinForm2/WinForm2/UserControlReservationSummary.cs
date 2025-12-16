using Hotel_kiosk;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_kiosk
{
    public partial class UserControlReservationSummary : UserControl
    {
        public event Action OnBackToMain;

        private Reservation _reservation;
        public UserControlReservationSummary(Reservation reservation)
        {
            InitializeComponent();
            _reservation = reservation;
            DisplayReservation();

            Language.LanguageChanged += SetLanguage;
            SetLanguage(Language.CurrentLanguage); // 현재 언어로 초기화
        }
        private void ShowUserControl(UserControl control)
        {
            panelCheckIn.Controls.Clear();

            control.Dock = DockStyle.Fill;
            panelCheckIn.Controls.Add(control);
        }


        private void DisplayReservation()
        {
            var r = _reservation;
            string lang = Language.CurrentLanguage;

            if (lang == "ko")
            {
                lblSummary.Text =
                    $"📌 예약번호   : {_reservation.ReservationId}\n" +
                    $"👤 고객 이름  : {_reservation.GuestName}\n" +
                    $"📞 전화번호   : {_reservation.PhoneNumber}\n" +
                    $"🏨 객실 유형  : {_reservation.RoomType}\n" +
                    $"🚻 성인/아동 : {_reservation.AdultCount}명 / {r.ChildCount}명\n" +
                    $"🚭 금연 여부  : {(_reservation.NonSmoking ? "예" : "아니오")}\n" +
                    $"🌇 객실 뷰    : {_reservation.View}\n" +
                    $"📅 체크인     : {_reservation.CheckInDate:yyyy-MM-dd}\n" +
                    $"📅 체크아웃   : {_reservation.CheckOutDate:yyyy-MM-dd}\n" +
                    $"🛌 총 숙박일  : {(_reservation.CheckOutDate - _reservation.CheckInDate).Days}박\n" +
                    $"💳 총 요금    : {_reservation.CalculateTotalPrice():N0}원";
            }
            else if (lang == "en")
            {
                lblSummary.Text =
                    $"📌 Reservation ID: {_reservation.ReservationId}\n" +
                    $"👤 Name           : {_reservation.GuestName}\n" +
                    $"📞 Phone Number   : {_reservation.PhoneNumber}\n" +
                    $"🏨 Room Type      : {_reservation.RoomType}\n" +
                    $"🚻 Adults/Children: {_reservation.AdultCount} / {_reservation.ChildCount}\n" +
                    $"🚭 Non-Smoking    : {(_reservation.NonSmoking ? "Yes" : "No")}\n" +
                    $"🌇 View           : {_reservation.View}\n" +
                    $"📅 Check-In       : {_reservation.CheckInDate:yyyy-MM-dd}\n" +
                    $"📅 Check-Out      : {_reservation.CheckOutDate:yyyy-MM-dd}\n" +
                    $"🛌 Nights         : {(_reservation.CheckOutDate - _reservation.CheckInDate).Days} nights\n" +
                    $"💳 Total Price    : {_reservation.CalculateTotalPrice():N0} KRW";
            }
            else if (lang == "zh")
            {
                lblSummary.Text =
                    $"📌 预订编号     : {_reservation.ReservationId}\n" +
                    $"👤 姓名         : {_reservation.GuestName}\n" +
                    $"📞 电话号码     : {_reservation.PhoneNumber}\n" +
                    $"🏨 房间类型     : {_reservation.RoomType}\n" +
                    $"🚻 成人/儿童    : {_reservation.AdultCount} / {_reservation.ChildCount}\n" +
                    $"🚭 是否禁烟     : {(_reservation.NonSmoking ? "是" : "否")}\n" +
                    $"🌇 房间景观     : {_reservation.View}\n" +
                    $"📅 入住日期     : {_reservation.CheckInDate:yyyy-MM-dd}\n" +
                    $"📅 退房日期     : {_reservation.CheckOutDate:yyyy-MM-dd}\n" +
                    $"🛌 住宿天数     : {(_reservation.CheckOutDate - _reservation.CheckInDate).Days}晚\n" +
                    $"💳 总金额       : {_reservation.CalculateTotalPrice():N0}韩元";
            }
            else if (lang == "ja")
            {
                lblSummary.Text =
                    $"📌 予約番号     : {_reservation.ReservationId}\n" +
                    $"👤 名前         : {_reservation.GuestName}\n" +
                    $"📞 電話番号     : {_reservation.PhoneNumber}\n" +
                    $"🏨 部屋タイプ   : {_reservation .RoomType}\n" +
                    $"🚻 大人/子供    : {_reservation.AdultCount} / {_reservation.ChildCount}\n" +
                    $"🚭 禁煙         : {(_reservation.NonSmoking ? "はい" : "いいえ")}\n" +
                    $"🌇 景観          : {_reservation.View}\n" +
                    $"📅 チェックイン : {_reservation.CheckInDate:yyyy-MM-dd}\n" +
                    $"📅 チェックアウト: {_reservation}.CheckOutDate:yyyy-MM-dd\n" +
                    $"🛌 宿泊数        : {(_reservation.CheckOutDate - _reservation.CheckInDate).Days}泊\n" +
                    $"💳 合計金額      : {_reservation.CalculateTotalPrice():N0}ウォン";
            }

            //lblSummary.Text =
            //    $"🧾 예약 상세 정보\n" +
            //    $"━━━━━━━━━━━━━━━━━━━━━\n" +
            //    $"📌 예약번호      : {_reservation.ReservationId}\n" +
            //    $"👤 고객 이름     : {_reservation.GuestName}\n" +
            //    $"📞 전화번호      : {_reservation.PhoneNumber}\n" +
            //    $"📅체크인 날짜    : {_reservation.CheckInDate:yyyy-MM-dd}\n" +
            //    $"📅체크아웃 날짜  : {_reservation.CheckOutDate:yyyy-MM-dd}\n" +
            //    $"🛌총 숙박 일수   : {_reservation.StayNights}박\n" +
            //    $"🏨 객실 유형     : {_reservation.RoomType}\n" +
            //    $"🚻 성인 / 아동   : {_reservation.AdultCount}명 / {_reservation.ChildCount}명\n" +
            //    $"🚭 금연 여부     : {(_reservation.NonSmoking ? "예" : "아니오")}\n" +
            //    $"🌇 객실 뷰       : {_reservation.View}\n" +
            //    $"🕒 예약 시간     : {_reservation.ReservedAt:yyyy-MM-dd HH:mm:ss}\n" +
            //    $"━━━━━━━━━━━━━━━━━━━━━";
        }
        //lblSummary.Text = _reservation.ToString();

        private void btnBack_Click(object sender, EventArgs e)
        {
            //OnBackToMain?.Invoke();
            ShowUserControl(new Hotel_Main());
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
                    btnBack.Text = "메인으로";
                    lblTitle.Text = "결제 완료";
                    btnCallStaff.Text = "직원 호출";
                    break;
                case "en":
                    btnBack.Text = "Back to Main";
                    lblTitle.Text = "Payment Completed";
                    btnCallStaff.Text = "Call Staff";
                    break;
                case "zh":
                    btnBack.Text = "返回主页";
                    lblTitle.Text = "支付完成";
                    btnCallStaff.Text = "呼叫工作人员";
                    break;
                case "ja":
                    btnBack.Text = "メインへ戻る";
                    lblTitle.Text = "支払い完了";
                    btnCallStaff.Text = "スタッフ呼出";
                    break;
            }
            DisplayReservation();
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
