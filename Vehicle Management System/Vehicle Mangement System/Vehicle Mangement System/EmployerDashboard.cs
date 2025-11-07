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
    public partial class EmployerDashboard : Form
    {
        public EmployerDashboard()
        {
            InitializeComponent();
        }
 
        

       
        

        private void button1_Click(object sender, EventArgs e)
        {
            CustomerPanel customerpanel = new CustomerPanel();
            customerpanel.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DriverPanel driverpanel = new DriverPanel();
            driverpanel.Show();
        }
    }
}
