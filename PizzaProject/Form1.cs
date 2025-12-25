using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblSize_Click(object sender, EventArgs e)
        {
           

        }
        float GetSelectedSizePrice()
        {
            if(rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }
            else if (rbMedium.Checked) 
            {
                return Convert.ToSingle(rbMedium.Tag);
            }
            else 
            {
                return Convert.ToSingle(rbLarge.Tag);
            }
        }
        float GetSelectedCrustPrice()
        {
            if (rbCrustThin.Checked)
            {
                return Convert.ToSingle(rbCrustThin.Tag);
            }
            else
            {
                return Convert.ToSingle(rbThickCrust.Tag);
            }
            
        }
        float GetSelectedToppingPrice()
        {
            float ToppingTotalPrice = 0;

            if(chkExtraCheese.Checked)
            {
                ToppingTotalPrice = ToppingTotalPrice+ Convert.ToSingle(chkExtraCheese.Tag);
            }
            if (chkMushrooms.Checked)
            {
                ToppingTotalPrice = ToppingTotalPrice + Convert.ToSingle(chkMushrooms.Tag);
            }
            if (chkTomatos.Checked)
            {
                ToppingTotalPrice = ToppingTotalPrice + Convert.ToSingle(chkTomatos.Tag);
            }
            if (chkBoxOnion.Checked)
            {
                ToppingTotalPrice = ToppingTotalPrice + Convert.ToSingle(chkBoxOnion.Tag);
            }
            if (chkBoxOlives.Checked)
            {
                ToppingTotalPrice = ToppingTotalPrice + Convert.ToSingle(chkBoxOlives.Tag);
            }
            if (chkBoxGreenPeppers.Checked)
            {
                ToppingTotalPrice = ToppingTotalPrice + Convert.ToSingle(chkBoxGreenPeppers.Tag);
            }
            return ToppingTotalPrice;
        }
        float CalculateTotalPrice()
        {
            return (GetSelectedSizePrice()+GetSelectedCrustPrice()+GetSelectedToppingPrice())*((int)numericUpDown1.Value);
        }
        void UpdateTotalPrice()
        {
            lblTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
        }
        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rbSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if (rbMedium.Checked)
            {
                lblSize.Text = "Medium";
                return;
            }

            if (rbLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }
        }
        void UpdateCrust()
        {
            UpdateTotalPrice();
            if (rbCrustThin.Checked)
            {
                lblCrust.Text = "Thin Crust";
                return;
            }

            if (rbThickCrust.Checked)
            {
                lblCrust.Text = "Thick Crust";
                return;
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice() ;

            string sToppings = "";

            if(chkExtraCheese.Checked) 
            {
                sToppings += "Extra Cheese";
            }

            if (chkBoxOnion.Checked)
            {
                sToppings += ", Onion";
            }

            if (chkMushrooms.Checked)
            {
                sToppings += ", Mushrooms";
            }

            if(chkBoxOlives.Checked)
            {
                sToppings += ", Olives";
            }

            if (chkTomatos.Checked)
            {
                sToppings += ", Tomatos";
            }

            if (chkBoxGreenPeppers.Checked)
            {
                sToppings += ", Green Pepper";
            }

            if(sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1,sToppings.Length-1).Trim();
            }

            if(sToppings=="")
            {
                sToppings = "No Toppings";
            }

            lblToppings.Text = sToppings;
        }
        void UpdateWhereToEat()
        {
            if (rbEatIn.Checked)
            {
                lblWhereToEat.Text = "Eat In";
                return;
            }

            if (rbTakeAway.Checked)
            {
                lblWhereToEat.Text = "Take Away";
                return;
            }
        }
        void ResetForm()
        {
            //reset Groups
            gpSize.Enabled = true;
            gpToppings.Enabled = true;
            gpCrustType.Enabled = true;
            gpWhereToEat.Enabled = true;

            //reset Size
            rbMedium.Checked = true;

            //reset Toppings

            chkExtraCheese.Checked = false;
            chkBoxOnion.Checked = false;
            chkMushrooms.Checked = false;   
            chkTomatos.Checked = false;
            chkBoxOlives.Checked = false;
            chkBoxGreenPeppers.Checked = false;

            //reset Crust Type

            rbCrustThin.Checked = true;

            //reset Where To Eat

            rbEatIn.Checked = true;

            //reset Order Button
            btnOrderPizza.Enabled = true;
        }
        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Confirm Order","Confirm",MessageBoxButtons.OKCancel,MessageBoxIcon.Information) == DialogResult.OK) 
            {
                MessageBox.Show("Order Placed Sucessfully","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);

                btnOrderPizza.Enabled = false;
                gpSize.Enabled = false;
                gpToppings.Enabled = false;
                gpCrustType.Enabled = false;
                gpWhereToEat.Enabled = false;
            }
            else
            {

            }
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
        void UpdateOrderSummary()
        {
            ResetForm();
            UpdateSize();
            UpdateToppings();
            UpdateCrust();
            UpdateWhereToEat();
            UpdateTotalPrice();

        }
        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbCrustThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkBoxOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkBoxOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkBoxGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeAway_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }
    }
}
