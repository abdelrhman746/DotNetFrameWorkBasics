using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Control_Part5
{
    public partial class frmErrorProvider : Form
    {
        public frmErrorProvider()
        {
            InitializeComponent();
        }

        private void txtbxFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(txtbxFirstName.Text))
            {
                e.Cancel = true;
                txtbxFirstName.Focus();
                errorProvider1.SetError(txtbxFirstName, "FirstName should have a value!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbxFirstName, "");
            }
        }

        private void txtbxLastName_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(txtbxLastName.Text))
            {
                e.Cancel = true;
                txtbxLastName.Focus();
                errorProvider1.SetError(txtbxLastName, "LastName should have a value!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbxLastName, "");
            }
        }
    }
}
