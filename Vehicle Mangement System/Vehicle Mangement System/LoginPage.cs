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
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();


            comboBox1.Items.Clear();
            comboBox1.Items.Add("Admin");
            comboBox1.Items.Add("Customer");
            comboBox1.Items.Add("Driver");
            comboBox1.Items.Add("Employer");

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string selectedRole = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedRole))
            {
                MessageBox.Show("Please select a role from the ComboBox.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (selectedRole == "Admin")
            {
                AdminRegestrationForm adminForm = new AdminRegestrationForm();
                adminForm.Show();
            }
            else if (selectedRole == "Customer")
            {
                RegestrationFormCustomer customerForm = new RegestrationFormCustomer();
                customerForm.Show();
            }
            else if (selectedRole == "Driver")
            {
                RegestrationFormDriver driverForm = new RegestrationFormDriver();
                driverForm.Show();
            }
            else if (selectedRole == "Employer")
            {
                RegestrationFormEmployer employeeForm = new RegestrationFormEmployer();
                employeeForm.Show();
            }
            else
            {
                MessageBox.Show("Unknown role selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedRole = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedRole))
            {
                MessageBox.Show("Please select a role from the ComboBox.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (selectedRole == "Customer")
            {
                Choose choiceForm = new Choose();
                choiceForm.Show();
            }
            else if(selectedRole =="Admin")
            { AdminDashboard admin = new AdminDashboard();
                admin.Show();
            }
            else if( selectedRole =="Employer")
            {
                EmployerDashboard employer = new EmployerDashboard();
                employer.Show();
                this.Hide();
            }

        }
    }
}
