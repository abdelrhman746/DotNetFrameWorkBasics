using System;
using System.Windows.Forms;

namespace Control_Part5
{
    public partial class frmTextBox : Form
    {
        public frmTextBox()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox5.Focus();
        }
    }
}
