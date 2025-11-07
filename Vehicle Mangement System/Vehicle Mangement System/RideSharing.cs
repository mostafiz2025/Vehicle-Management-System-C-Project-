using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vehicle_Mangement_System
{
    public partial class RideSharing : Form
    {
        public RideSharing()
        {
            InitializeComponent();


            comboBox1.Items.AddRange(new string[] { "AIUB GATE", "BASHUNDHARA", "GULSHAN", "UTTARA", "MIRPUR","BANANI","BADDA" });
            comboBox2.Items.AddRange(new string[] { "AIUB GATE", "BASHUNDHARA", "GULSHAN", "UTTARA", "MIRPUR", "BANANI", "BADDA" });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string fromLocation = comboBox1.SelectedItem?.ToString();
            string toLocation = comboBox2.SelectedItem?.ToString();

            
            if (string.IsNullOrEmpty(fromLocation) || string.IsNullOrEmpty(toLocation))
            {
                MessageBox.Show("Please select both 'From' and 'To' locations.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int selectedCount = 0;
            if (checkBox1.Checked) selectedCount++;
            if (checkBox2.Checked) selectedCount++;
            if (checkBox3.Checked) selectedCount++;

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


            
            PaymentRideSharing paymentride = new PaymentRideSharing(); 
             paymentride.Show();
            this.Hide(); 
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
