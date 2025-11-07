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
    public partial class Inventory_Bike_ : Form
    {
        public Inventory_Bike_()
        {
            InitializeComponent();

        

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

      

       
      
    

        private void button2_Click(object sender, EventArgs e)
        {
            PaymentBuy buy = new PaymentBuy();
            buy.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            PaymentBuy buy = new PaymentBuy();

            buy.Show();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            PaymentBuy buy = new PaymentBuy();
            buy.Show();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            PaymentBuy buy = new PaymentBuy();
            buy.Show();

        }
    }
}

