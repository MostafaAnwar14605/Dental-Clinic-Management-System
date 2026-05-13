using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dentist_system.forms
{
    public partial class Home : Form
  
    {
        SqlConnection con = new SqlConnection(
                 "Data Source=Anwar\\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;TrustServerCertificate=true"
             );
        public Home()
        {
            InitializeComponent();
            label3.Text = DateTime.Now.ToLongDateString();
            label4.Text = DateTime.Now.ToShortTimeString();
        }

        private void Home_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LogIn f = new LogIn();
            f.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Patient f = new Patient();
            f.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            appointment f = new appointment();
            f.Show();
            this.Hide();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            medicalrecords f = new medicalrecords();
            f.Show();
        }
    }
}
