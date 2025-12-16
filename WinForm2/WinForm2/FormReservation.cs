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
    public partial class FormReservation : Form
    {
        public event Action OnBackToMain;
        public FormReservation()
        {
            InitializeComponent();
            UpdateTotalGuests();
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
            MessageBox.Show("금연 객실이 선택되었습니다.");
        }

        private void rdCityView_CheckedChanged(object sender, EventArgs e)
        {
            MessageBox.Show("시티뷰 객실이 선택되었습니다.");
        }

        private void rdOceanView_CheckedChanged(object sender, EventArgs e)
        {
            MessageBox.Show("오션뷰 객실이 선택되었습니다.");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if(cmbRoomType.SelectedIndex == -1)
            {
                MessageBox.Show("객실 유형을 선택해주세요.");
                return;
            }
            
            int adult = (int)nudAdult.Value;
            int child = (int)nudChild.Value;
            int total = adult + child;

            if(total == 0)
            {
                MessageBox.Show("인원을 선택해주세요.");
                return;
            }

            if(!rdCityView.Checked && !rdOceanView.Checked)
            {
                MessageBox.Show("객실 뷰를 선택해주세요.");
                return;
            }
            
            string roomType = cmbRoomType.SelectedItem.ToString();
            bool nonSmoking = chkNinSmoking.Checked;
            string view = rdCityView.Checked ? "시티뷰" : "오션뷰";
            
            string msg = $"예약 정보:\n" +
                         $"- 객실 유형: {roomType}\n" +
                         $"- 성인: {adult}명, 아동: {child}명\n" +
                         $"- 총 인원: {total}명\n" +
                         $"- 금연 여부: {(nonSmoking ? "예" : "아니오")}\n" +
                         $"- 객실 뷰: {view}";

            MessageBox.Show(msg, "예약 확인");
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            OnBackToMain?.Invoke();
            this.Close();
        }
        private void UpdateTotalGuests()
        {
            int total = (int)nudAdult.Value + (int)nudChild.Value;
            lbTotalGuests.Text = $"총 인원: {total}명";
        }
    }
}
