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
    public partial class Inventory : Form
    {
        public Inventory()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Inventory_car_ inventoryCarForm = new Inventory_car_();

          
            this.Hide();
 
            inventoryCarForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Inventory_Bike_ inventoryCarForm = new Inventory_Bike_();

            
            this.Hide();

            inventoryCarForm.Show();
        }
    }
}
