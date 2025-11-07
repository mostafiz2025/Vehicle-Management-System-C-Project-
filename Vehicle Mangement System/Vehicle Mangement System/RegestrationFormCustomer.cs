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
    public partial class RegestrationFormCustomer : Form
    {
        public RegestrationFormCustomer()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {

            
            string Name = textBox1.Text;

            string Email = textBox2.Text;
            string Address = textBox3.Text;
            string Mobile_Number = textBox4.Text;

            string NID_Number = textBox5.Text;
           // string Driving_licence_Number = textBox6.Text;
            string User_Name = textBox7.Text;
            string password = textBox8.Text;
            string confirmPassword = textBox9.Text;
            DateTime selectedDate = dateTimePicker1.Value;

            
            if (string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Mobile_Number) || string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword)
                ||// string.IsNullOrEmpty(Driving_licence_Number) || string.IsNullOrEmpty(User_Name)
                || string.IsNullOrEmpty(NID_Number) || string.IsNullOrEmpty(Address))
            {
                MessageBox.Show("Please fill in all the fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            
            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

         
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



         
            if (selectedDate > DateTime.Now)
            {
                MessageBox.Show("The selected date cannot be in the future.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            MessageBox.Show("Registration successful! Redirecting to login...", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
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

       // private void textBox6_TextChanged(object sender, EventArgs e)
       // {

        //}

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox8.PasswordChar = checkBox1.Checked ? '\0' : '*';

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            textBox9.PasswordChar = checkBox2.Checked ? '\0' : '*';

        }
    }
}
