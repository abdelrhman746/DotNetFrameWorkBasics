using System;
using System.Windows.Forms;

namespace Control_Part5
{
    public partial class frmMessageBox : Form
    {
        public frmMessageBox()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hi this is a message!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hi this is a message!", "This is a Title");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure?", "Confirm!", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                //do something
                MessageBox.Show("User Pressed Ok");
            }


        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure?", "Confirm!", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                //do something
                MessageBox.Show("User Pressed Ok");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure?", "Confirm!", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                //do something
                MessageBox.Show("User Pressed Ok");
            }
        }
    }
}
