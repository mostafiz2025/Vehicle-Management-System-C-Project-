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
    public partial class EmployerRegestration : Form
    {
        public EmployerRegestration()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Capture input fields
            string NID = textBox5.Text;
            string Address = textBox3.Text;
            string Name = textBox1.Text;
            string Mobile_Number = textBox4.Text;
            string Email = textBox2.Text;
            string drivinglicence = textBox9.Text;
            string UserName = textBox6.Text;
            string password = textBox7.Text;
            string confirmPassword = textBox8.Text;
            DateTime selectedDate = dateTimePicker1.Value;

            // Validate required fields
            if (string.IsNullOrEmpty(NID) || string.IsNullOrEmpty(drivinglicence) ||
                string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Address) ||
                string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Mobile_Number) ||
                string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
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

            // Navigate to LoginForm
            Form1 loginForm = new Form1();
            loginForm.Show(); // Show Login Form
            this.Hide(); // Hide the current form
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

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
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
    }
}
