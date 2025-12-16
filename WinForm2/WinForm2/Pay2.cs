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
    public partial class Pay2 : UserControl
    {
        public Pay2()
        {
            InitializeComponent();
        }
        
        public void SetMessage(string  message)
        {
            lblPay.Text = message;
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
