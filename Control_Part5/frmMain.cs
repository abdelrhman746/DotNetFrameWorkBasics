using System;
using System.Windows.Forms;

namespace Control_Part5
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnShowPart1_Click(object sender, EventArgs e)
        {
            Form frm1 = new Form1();

            frm1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frm1 = new Form1();

            frm1.ShowDialog();
        }

        private void btnMessageBoxForm_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmMessageBox();

            frm1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmChkRadioGroup();

            frm1.ShowDialog();
        }

        private void btntb_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmTextBox();

            frm1.ShowDialog();
        }

        private void btnPictureBox_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmPictureBox();

            frm1.ShowDialog();
        }

        private void btnMaskedTextBox_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmMaskedTextBox();

            frm1.ShowDialog();
        }

        private void btnComboBox_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmComboBox();

            frm1.ShowDialog();
        }

        private void btnLinkLable_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmLinkLable();

            frm1.ShowDialog();
        }

        private void btnCheckedListBox_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmCheckedListBox();

            frm1.ShowDialog();
        }

        private void btnDateTimePicker_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmDateTimePicker();

            frm1.ShowDialog();
        }

        private void btnMonthCalender_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmMonthCalender();

            frm1.ShowDialog();
        }

        private void btnTimer_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmTimer();

            frm1.ShowDialog();
        }

        private void btnNotifyIcon_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmNotifyIcon();

            frm1.ShowDialog();
        }

        private void btnTreeView_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmTreeView();

            frm1.ShowDialog();
        }

        private void btnListView_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmListView1();

            frm1.ShowDialog();
        }

        private void btnErrorProvider_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmErrorProvider();

            frm1.ShowDialog();
        }

        private void btnTrackBar_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmTrackBar();
            
            frm1.ShowDialog();
        }

        private void btnNumericUpDown_Click(object sender, EventArgs e)
        {
            Form form1 = new frmNumericUpDown();

            form1.ShowDialog();
        }

        private void btnProgressBar_Click(object sender, EventArgs e)
        {
            Form frm = new frmProgressBar();

            frm.ShowDialog();
        }

        private void btnTabsControl_Click(object sender, EventArgs e)
        {
            Form frm = new frmTabsControl();

            frm.ShowDialog();
        }

        private void btnGroupBoxVsPanel_Click(object sender, EventArgs e)
        {
            Form frm = new frmGroupBoxVsPanel();

            frm.ShowDialog();
        }

        private void btnDialogs_Click(object sender, EventArgs e)
        {
            Form frm = new frmColorDialog();   

            frm.ShowDialog();
        }
    }
}
