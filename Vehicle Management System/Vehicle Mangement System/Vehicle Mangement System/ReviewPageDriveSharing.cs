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
    public partial class ReviewPageDriveSharing : Form

    {
        private List<CheckBox> checkBoxes;
        public ReviewPageDriveSharing()
        {
            InitializeComponent();
            InitializeCheckBoxList();
        }
        private void InitializeCheckBoxList()
        {
            // Add all checkboxes to a list for easy iteration
            checkBoxes = new List<CheckBox>
            {
                checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6,
                checkBox7, checkBox8, checkBox9, checkBox10, checkBox11, checkBox12,
                checkBox13, checkBox14
            };

            // Attach event handler to each checkbox
            foreach (var checkBox in checkBoxes)
            {
                checkBox.CheckedChanged += CheckBox_CheckedChanged;
            }

            // Initially disable the button until all checkboxes are checked
            button1.Enabled = false;
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            // Check if all checkboxes are checked (either true or false)
            if (checkBoxes.All(cb => cb.Checked || !cb.Checked)) // Ensures all are either checked or unchecked
            {
                button1.Enabled = true; // Enable the button
            }
            else
            {
                button1.Enabled = false; // Keep it disabled
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Ensure all checkboxes are checked before proceeding
            if (checkBoxes.All(cb => cb.Checked || !cb.Checked))
            {
                WelcomeMessage welcomePage = new WelcomeMessage();
                welcomePage.Show();
                this.Hide(); // Hide the current form
            }
            else
            {
                MessageBox.Show("Please answer all questions before proceeding.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox11_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox12_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox13_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox14_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
