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
using System.Xml.Linq;
using WinForm2;

namespace Hotel_kiosk
{
    public partial class UserControlCheckIn : UserControl
    {

        public UserControlCheckIn()
        {
            InitializeComponent();
            SetLanguage(Language.CurrentLanguage); // 초기 설정
            Language.LanguageChanged += SetLanguage;
        }

        private void ShowUserControl(UserControl control)
        {
            var parentForm = this.FindForm() as Form1; // Form1이 메인 폼일 경우

            if (this.Parent is Panel parentPanel)
            {
                parentPanel.Controls.Clear();
                control.Dock = DockStyle.Fill;
                parentPanel.Controls.Add(control);
            }
        }
        private Reservation _reservation;

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string reservationId = tbId.Text.Trim();
            string name = tbName1.Text.Trim();
            string number = tbNumber1.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(number) || string.IsNullOrWhiteSpace(reservationId))
            {
                switch (Language.CurrentLanguage)
                {
                    case "ko":
                        MessageBox.Show("이름과 전화번호, 예약번호를 모두 입력해주세요.");
                        break;
                    case "en":
                        MessageBox.Show("Please enter your name, phone number, and reservation ID.");
                        break;
                    case "zh":
                        MessageBox.Show("请输入姓名、电话号码和预订编号。");
                        break;
                    case "ja":
                        MessageBox.Show("名前、電話番号、予約番号を入力してください。");
                        break;
                }
                return;
            }

            var match = ReservationStore.All.FirstOrDefault(r =>
                r.GuestName == name && r.PhoneNumber == number && r.ReservationId == reservationId);

            if (match != null)
            {
                if (match.IsCheckedIn)
                {
                    switch (Language.CurrentLanguage)
                    {
                        case "ko":
                            MessageBox.Show("이미 체크인한 예약입니다.", "체크인 불가");
                            break;
                        case "en":
                            MessageBox.Show("This reservation has already been checked in.", "Check-In Not Allowed");
                            break;
                        case "zh":
                            MessageBox.Show("该预订已办理入住。", "无法办理入住");
                            break;
                        case "ja":
                            MessageBox.Show("すでにチェックイン済みの予約です。", "チェックイン不可");
                            break;
                    }
                    return;
                }

                Random rand = new Random();
                match.RoomNumber = $"{rand.Next(100, 999)}";

                match.IsCheckedIn = true;

                switch (Language.CurrentLanguage)
                {
                    case "ko":
                        MessageBox.Show(
                            $"예약 상세 정보\n" +
                            $"━━━━━━━━━━━━━━━━━━━━━\n" +
                            $"📌 예약번호      : {match.ReservationId}\n" +
                            $"👤 고객 이름     : {match.GuestName}\n" +
                            $"📞 전화번호      : {match.PhoneNumber}\n" +
                            $"📅 체크인        : {match.CheckInDate:yyyy-MM-dd}\n" +
                            $"📅 체크아웃      : {match.CheckOutDate:yyyy-MM-dd}\n" +
                            $"🛌 숙박 일수     : {match.StayNights}박\n" +
                            $"🏨 객실 유형     : {match.RoomType}\n" +
                            $"🚻 성인 / 아동   : {match.AdultCount}명 / {match.ChildCount}명\n" +
                            $"🚭 금연 여부     : {(match.NonSmoking ? "예" : "아니오")}\n" +
                            $"🌇 객실 뷰       : {match.View}\n" +
                            $"🕒 예약 시간     : {match.ReservedAt:yyyy-MM-dd HH:mm:ss}\n" +
                            $"━━━━━━━━━━━━━━━━━━━━━", "예약 정보");

                        MessageBox.Show($"체크인 성공!\n🔑 객실 번호: {match.RoomNumber}", "체크인 완료");
                        break;

                    case "en":
                        MessageBox.Show(
                            $"Reservation Details\n" +
                            $"━━━━━━━━━━━━━━━━━━━━━\n" +
                            $"📌 ID            : {match.ReservationId}\n" +
                            $"👤 Name          : {match.GuestName}\n" +
                            $"📞 Phone         : {match.PhoneNumber}\n" +
                            $"📅 Check-In      : {match.CheckInDate:yyyy-MM-dd}\n" +
                            $"📅 Check-Out     : {match.CheckOutDate:yyyy-MM-dd}\n" +
                            $"🛌 Nights        : {match.StayNights}\n" +
                            $"🏨 Room Type     : {match.RoomType}\n" +
                            $"🚻 Adults/Children: {match.AdultCount} / {match.ChildCount}\n" +
                            $"🚭 Non-Smoking   : {(match.NonSmoking ? "Yes" : "No")}\n" +
                            $"🌇 View          : {match.View}\n" +
                            $"🕒 Reserved At   : {match.ReservedAt:yyyy-MM-dd HH:mm:ss}\n" +
                            $"━━━━━━━━━━━━━━━━━━━━━", "Reservation Info");

                        MessageBox.Show($"Check-in successful!\n🔑 Room Number: {match.RoomNumber}", "Check-In Complete");
                        break;

                    case "zh":
                        MessageBox.Show(
                            $"预订详情\n" +
                            $"━━━━━━━━━━━━━━━━━━━━━\n" +
                            $"📌 编号          : {match.ReservationId}\n" +
                            $"👤 姓名          : {match.GuestName}\n" +
                            $"📞 电话号码      : {match.PhoneNumber}\n" +
                            $"📅 入住日期      : {match.CheckInDate:yyyy-MM-dd}\n" +
                            $"📅 退房日期      : {match.CheckOutDate:yyyy-MM-dd}\n" +
                            $"🛌 住宿天数      : {match.StayNights}晚\n" +
                            $"🏨 房间类型      : {match.RoomType}\n" +
                            $"🚻 成人 / 儿童   : {match.AdultCount} / {match.ChildCount}\n" +
                            $"🚭 禁烟          : {(match.NonSmoking ? "是" : "否")}\n" +
                            $"🌇 房间景观      : {match.View}\n" +
                            $"🕒 预订时间      : {match.ReservedAt:yyyy-MM-dd HH:mm:ss}\n" +
                            $"━━━━━━━━━━━━━━━━━━━━━", "预订信息");

                        MessageBox.Show($"入住成功！\n🔑 房间号: {match.RoomNumber}", "入住完成");
                        break;

                    case "ja":
                        MessageBox.Show(
                            $"予約詳細情報\n" +
                            $"━━━━━━━━━━━━━━━━━━━━━\n" +
                            $"📌 予約番号      : {match.ReservationId}\n" +
                            $"👤 名前          : {match.GuestName}\n" +
                            $"📞 電話番号      : {match.PhoneNumber}\n" +
                            $"📅 チェックイン  : {match.CheckInDate:yyyy-MM-dd}\n" +
                            $"📅 チェックアウト: {match.CheckOutDate:yyyy-MM-dd}\n" +
                            $"🛌 宿泊数        : {match.StayNights}泊\n" +
                            $"🏨 部屋タイプ    : {match.RoomType}\n" +
                            $"🚻 大人 / 子供   : {match.AdultCount} / {match.ChildCount}\n" +
                            $"🚭 禁煙          : {(match.NonSmoking ? "はい" : "いいえ")}\n" +
                            $"🌇 眺め          : {match.View}\n" +
                            $"🕒 予約日時      : {match.ReservedAt:yyyy-MM-dd HH:mm:ss}\n" +
                            $"━━━━━━━━━━━━━━━━━━━━━", "予約情報");

                        MessageBox.Show($"チェックイン成功！\n🔑 部屋番号: {match.RoomNumber}", "チェックイン完了");
                        break;
                }

                ShowUserControl(new Hotel_Main());
            }

            else
            {
                switch (Language.CurrentLanguage)
                {
                    case "ko":
                        MessageBox.Show("일치하는 예약 정보가 없습니다.\n입력한 정보를 다시 확인해주세요.", "체크인 실패");
                        break;
                    case "en":
                        MessageBox.Show("No matching reservation found.\nPlease check your input.", "Check-In Failed");
                        break;
                    case "zh":
                        MessageBox.Show("未找到匹配的预订信息。\n请检查您的输入。", "入住失败");
                        break;
                    case "ja":
                        MessageBox.Show("一致する予約情報が見つかりません。\n入力内容をご確認ください。", "チェックイン失敗");
                        break;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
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

        private void SetLanguage(string lang)
        {
            switch (lang)
            {
                case "ko":
                    lblTitle.Text = "체크인";
                    lblId.Text = "▷ 예약번호";
                    lblName.Text = "▷ 이름";
                    lblNumber.Text = "▷ 전화번호";
                    btnSubmit.Text = "확인";
                    btnCancel.Text = "취소";
                    btnCallStaff.Text = "직원 호출";
                    break;
                case "en":
                    lblTitle.Text = "Check-In";
                    lblId.Text = "▷ Reservation ID";
                    lblName.Text = "▷ Name";
                    lblNumber.Text = "▷ Phone Number";
                    btnSubmit.Text = "Submit";
                    btnCancel.Text = "Cancel";
                    btnCallStaff.Text = "Call Staff";
                    break;
                case "zh":
                    lblTitle.Text = "入住";
                    lblId.Text = "▷ 预订编号";
                    lblName.Text = "▷ 姓名";
                    lblNumber.Text = "▷ 电话号码";
                    btnSubmit.Text = "确认";
                    btnCancel.Text = "取消";
                    btnCallStaff.Text = "呼叫工作人员";
                    break;
                case "ja":
                    lblTitle.Text = "チェックイン";
                    lblId.Text = "▷ 予約番号";
                    lblName.Text = "▷ 名前";
                    lblNumber.Text = "▷ 電話番号";
                    btnSubmit.Text = "確認";
                    btnCancel.Text = "キャンセル";
                    btnCallStaff.Text = "スタッフ呼出";
                    break;
            }
        }
    }
}
