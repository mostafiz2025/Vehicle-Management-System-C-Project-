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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CustomerPanel customerpanel = new CustomerPanel();
            customerpanel.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           EmployeePanel employee = new EmployeePanel();
            employee.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DriverPanel driverpanel = new DriverPanel();
            driverpanel.Show();
        }
    }
}
