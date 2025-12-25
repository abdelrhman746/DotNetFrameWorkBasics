using PictureBoxExcercise.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PictureBoxExcercise
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = ((RadioButton)sender).Tag.ToString();
            pictureBox1.Image = Resources.Boy;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = ((RadioButton)sender).Tag.ToString();
            pictureBox1.Image = Resources.Girl;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = ((RadioButton)sender).Tag.ToString();
            pictureBox1.Image = Resources.Book;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = ((RadioButton)sender).Tag.ToString();
            pictureBox1.Image = Resources.Pen;
        }
    }
}
