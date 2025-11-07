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
    public partial class BkashPayment : Form
    {
        private string generatedCode;
        public BkashPayment()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void BkashPayment_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("150");
            comboBox1.Items.Add("220");
            comboBox1.Items.Add("300");
            comboBox1.Items.Add("500");
            comboBox1.Items.Add("320");
            comboBox1.Items.Add("400");
            comboBox1.Items.Add("450");
            comboBox1.Items.Add("350");
            comboBox1.Items.Add("600");


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string selectedAmount = comboBox1.SelectedItem?.ToString();
            string phoneNumber = textBox1.Text;

            
            if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length != 11)
            {
                MessageBox.Show("Please enter a valid 11-digit phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(selectedAmount))
            {
                MessageBox.Show("Please select a payment amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        

        
        generatedCode = GenerateVerificationCode();
        MessageBox.Show($"A verification code has been sent to {phoneNumber}. Code: {generatedCode} (for testing purposes).",
     
            "Verification Code Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);

            VerificationCode pinCodeForm = new VerificationCode(generatedCode);
            pinCodeForm.Show();
            this.Hide();
        }
        private string GenerateVerificationCode()
        {
            
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }
        
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

    }
}
