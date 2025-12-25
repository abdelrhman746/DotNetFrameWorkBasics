using System;
using System.Windows.Forms;

namespace Control_Part5
{
    public partial class frmMaskedTextBox : Form
    {
        public frmMaskedTextBox()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.MaskFull)
            {
                MessageBox.Show("successful!", "successful!");
            }
        }
    }
}
