using ComboBoxExercise.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComboBoxExercise
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedItem.ToString().ToLower())
            {
                case "boy":
                    pictureBox.Image = Resources.Boy;
                    label1.Text = "Boy";
                    break;
                case "book":
                    pictureBox.Image = Resources.Book;
                    label1.Text = "Book";
                    break;
                case "girl":
                    pictureBox.Image = Resources.Girl;
                    label1.Text = "Girl";
                    break;
                case "pen":
                    pictureBox.Image = Resources.Pen;
                    label1.Text = "Pen";
                    break;
            }
        }
    }
}
