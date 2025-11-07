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
    public partial class DriverRegestraion : Form
    {
        public DriverRegestraion()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Capture input fields
            string nid = textBox5.Text.Trim();
            string address = textBox3.Text.Trim();
            string name = textBox1.Text.Trim();
            string mobile_Number = textBox4.Text.Trim();
            string email = textBox2.Text.Trim();
            string drivingLicence = textBox9.Text.Trim();
            string userName = textBox6.Text.Trim();
            string password = textBox7.Text.Trim();
            string confirmPassword = textBox8.Text.Trim();
            DateTime selectedDate = dateTimePicker1.Value;

            // Validate required fields
            if (string.IsNullOrEmpty(nid) || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(Name) ||
                string.IsNullOrEmpty(mobile_Number) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(drivingLicence) ||
                string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Please fill in all the fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate password length
            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate password match
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate date selection
            if (selectedDate > DateTime.Now)
            {
                MessageBox.Show("The selected date cannot be in the future.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Registration successful
            MessageBox.Show("Registration successful! Redirecting to login...", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Navigate to Login Form
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void DriverRegestraion_Load(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            textBox7.PasswordChar = checkBox3.Checked ? '\0' : '*';
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            textBox8.PasswordChar = checkBox4.Checked ? '\0' : '*';
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
