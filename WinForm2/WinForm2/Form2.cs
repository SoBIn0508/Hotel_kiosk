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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            var main = new Hotel_Main();
            main.Dock = DockStyle.Fill;
            panelMain.Controls.Add(main);
        }
        public Panel MainPanel => panelMain;

    }
}
