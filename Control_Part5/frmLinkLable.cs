using System.Windows.Forms;

namespace Control_Part5
{
    public partial class frmLinkLable : Form
    {
        public frmLinkLable()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel1.LinkVisited = true;
            System.Diagnostics.Process.Start("https://programmingadvices.com");
        }
    }
}
