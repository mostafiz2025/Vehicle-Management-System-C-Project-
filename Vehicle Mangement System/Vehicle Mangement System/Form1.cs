namespace Vehicle_Mangement_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();



           
        }




      

        private void button1_Click_1(object sender, EventArgs e)
        {
            LoginPage login = new LoginPage();
            login.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            MembersDetails member = new MembersDetails();
            member.Show();
            this.Hide();
        }
    }
}