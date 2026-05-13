using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace dentist_system
{
    public partial class LogIn : Form
    {

        SqlConnection con = new SqlConnection(
                "Data Source=Anwar\\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;TrustServerCertificate=true"
            );

        public LogIn()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            this.button1.Click += button1_Click;

            this.BackColor = Color.FromArgb(253, 253, 253);
            pass.UseSystemPasswordChar = true;
            chB.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult x = MessageBox.Show("Are you sure to close program?", "warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (x == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.BringToFront();
            button1.Visible = true;
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            button1.BackColor = Color.Red;
            button1.ForeColor = Color.White;
            button1.Text = "X";
        }

        private void chB_CheckedChanged(object sender, EventArgs e)
        {
            if (chB.Checked == true)
            {
                pass.UseSystemPasswordChar = false;
                open_eye.Visible = true;
                close_eye.Visible = false;
            }
            else
            {
                pass.UseSystemPasswordChar = true;
                open_eye.Visible = false;
                close_eye.Visible = true;
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Users WHERE Username=@user AND Password=@pass";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@user", user.Text.Trim());
                cmd.Parameters.AddWithValue("@pass", pass.Text.Trim());

                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    forms.Home f = new forms.Home();
                    f.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Login Failed",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void user_TextChanged(object sender, EventArgs e)
        {

        }
    }
}