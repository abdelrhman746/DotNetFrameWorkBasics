using System;
using System.Windows.Forms;

namespace Control_Part5
{
    public partial class frmTimer : Form
    {
        public frmTimer()
        {
            InitializeComponent();
        }
        private int Count = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            Count++;
            label1.Text = Count.ToString();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
        }
    }
}
