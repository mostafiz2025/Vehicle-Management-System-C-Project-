using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Vehicle_Mangement_System
{
    public partial class PaymentRideSharing : Form
    {
        public PaymentRideSharing()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (checkBox1.Checked)
            {
              
                MessageBox.Show("Greatful customer!", "Thank You", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReviewPageDriveSharing reviewPage = new ReviewPageDriveSharing(); // Replace with your review form
                reviewPage.Show();
                this.Hide(); 
            }
            else if (checkBox2.Checked)
            {
               
                BkashPayment bkashPage = new BkashPayment(); 
                bkashPage.Show();
                this.Hide(); 
            }



            int selectedCount = 0;
            if (checkBox1.Checked) selectedCount++;
            if (checkBox2.Checked) selectedCount++;


            if (selectedCount == 0)
            {
                MessageBox.Show("Please select at least one option.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (selectedCount > 1)
            {
                MessageBox.Show("Please select only one option.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
