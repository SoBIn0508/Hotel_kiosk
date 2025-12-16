using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_kiosk
{
    public partial class Pay : UserControl
    {
        public Pay(Reservation reservation)
        {
            InitializeComponent();
            _reservation = reservation;
            SetLanguage(Language.CurrentLanguage);
            Language.LanguageChanged += SetLanguage;
            lblAmount.Text = $"총 결제 금액: {reservation.CalculateTotalPrice():N0}원";
        }
        private Reservation _reservation;


        private void ShowUserControl(UserControl control)
        {
            panelPay.Controls.Clear();

            control.Dock = DockStyle.Fill;
            panelPay.Controls.Add(control);
        }

        private async Task ProcessPayment(string method)
        {
            ReservationStore.Add(_reservation);

            string lang = Language.CurrentLanguage;

            //string processinhMessasge = "";
            //string prossingTitle = "";
            string message = "";
            string title = "";

            switch (lang)
            {
                case "ko":
                    //processinhMessasge = "결제 중입니다.\n잠시만 기다려주세요.";
                    //prossingTitle = "결제 진행 중";
                    message = $"{method}로 {_reservation.CalculateTotalPrice():N0}원이 결제되었습니다.\n예약이 완료되었습니다!";
                    title = "결제 완료";
                    break;
                case "en":
                    message = $"{_reservation.CalculateTotalPrice():N0} KRW has been paid via {method}.\nReservation completed!";
                    title = "Payment Complete";
                    break;
                case "zh":
                    message = $"已通过{method}支付{_reservation.CalculateTotalPrice():N0}韩元。\n预订已完成！";
                    title = "支付完成";
                    break;
                case "ja":
                    message = $"{method}で{_reservation.CalculateTotalPrice():N0}ウォンの支払いが完了しました。\n予約が完了しました！";
                    title = "支払い完了";
                    break;
            }
            //MessageBox.Show(processinhMessasge, prossingTitle);
            MessageBox.Show(message, title);

            ShowUserControl(new UserControlReservationSummary(_reservation));
        }

        private void btnCard_Click(object sender, EventArgs e)
        {
            ProcessPayment("카드");
            ShowUserControl(new UserControlReservationSummary(_reservation));
        }

        private void btnKakaoPay_Click(object sender, EventArgs e)
        {
            ProcessPayment("카카오페이");
            ShowUserControl(new UserControlReservationSummary(_reservation));
        }

        private void btnNaverPay_Click(object sender, EventArgs e)
        {
            ProcessPayment("네이버페이");
            ShowUserControl(new UserControlReservationSummary(_reservation));
        }

        private void btnPayco_Click(object sender, EventArgs e)
        {
            ProcessPayment("페이코");
            ShowUserControl(new UserControlReservationSummary(_reservation));
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UserControlMain1());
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

        private void btnSamsung_Click(object sender, EventArgs e)
        {
            ProcessPayment("삼성페이");
            ShowUserControl(new UserControlReservationSummary(_reservation));
        }

        private void btnToss_Click(object sender, EventArgs e)
        {
            ProcessPayment("토스");
            ShowUserControl(new UserControlReservationSummary(_reservation));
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
                    lblAmount.Text = $"총 결제 금액: {_reservation.CalculateTotalPrice():N0}원";
                    lblPay.Text = $"결제 수단을 선택해주세요.";
                    lblStaff.Text = $"현금 결제는 직원을 호출해주세요.";
                    btnCallStaff.Text = "직원 호출";
                    btnCancel.Text = "취소";
                    break;
                case "en":
                    lblAmount.Text = $"Total Amount: {_reservation.CalculateTotalPrice():N0} KRW";
                    lblPay.Text = $"Please select a payment method.";
                    lblStaff.Text = $"For cash payment, please call a staff member.";
                    btnCallStaff.Text = "Call Staff";
                    btnCancel.Text = "Cancel";
                    break;
                case "zh":
                    lblAmount.Text = $"总金额: {_reservation.CalculateTotalPrice():N0} 韩元";
                    lblPay.Text = $"请选择付款方式。";
                    lblStaff.Text = $"如需现金支付，请呼叫工作人员";         
                    btnCallStaff.Text = "呼叫工作人员";
                    btnCancel.Text = "取消";
                    break;
                case "ja":
                    lblAmount.Text = $"合計金額: {_reservation.CalculateTotalPrice():N0}ウォン";
                    lblPay.Text = $"お支払い方法を選択してください。";
                    lblStaff.Text = $"現金でのお支払いはスタッフを呼んでください。";
                    btnCallStaff.Text = "スタッフ呼出";
                    btnCancel.Text = "キャンセル";
                    break;
            }
        }
    }
}
