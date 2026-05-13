using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace dentist_system.forms
{
    public partial class Patient : Form
    {
        SqlConnection con = new SqlConnection(
           "Data Source=Anwar\\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;TrustServerCertificate=true"
       );


        public Patient()
        {
            InitializeComponent();
        }

        //  LOAD 
        private void Patient_Load(object sender, EventArgs e)
        {
            LoadPatients();
        }

        //  LOAD DATA
        private void LoadPatients()
        {
            try
            {
                string query = "SELECT * FROM patients";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        //CLEAR 
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            label7.Text = "";

            radioButton1.Checked = false;
            radioButton2.Checked = false;

            dateTimePicker1.Value = DateTime.Now;
        }

        // CLOSE 
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // BACK 
        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            new forms.Home().Show();
        }

        //  ADD 
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Enter patient name");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Enter phone");
                return;
            }

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Select gender");
                return;
            }

            try
            {
                con.Open();

                int age = DateTime.Now.Year - dateTimePicker1.Value.Year;
                if (dateTimePicker1.Value > DateTime.Now.AddYears(-age))
                    age--;

                string query = @"INSERT INTO patients 
                (patient_name, birth_date, age, phone, gender)
                VALUES (@name, @date, @age, @phone, @gender)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", textBox2.Text);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@phone", textBox3.Text);
                cmd.Parameters.AddWithValue("@gender", radioButton1.Checked ? "Female" : "Male");

                cmd.ExecuteNonQuery();

                MessageBox.Show("Patient Added Successfully");

                con.Close();
                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // DELETE 
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Enter ID");
                return;
            }

            try
            {
                con.Open();

                string query = "DELETE FROM patients WHERE patient_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Deleted Successfully");

                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        //  UPDATE 
        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Select patient first");
                return;
            }

            try
            {
                con.Open();

                int age = DateTime.Now.Year - dateTimePicker1.Value.Year;
                if (dateTimePicker1.Value > DateTime.Now.AddYears(-age))
                    age--;

                string query = @"UPDATE patients
                                 SET patient_name=@name,
                                     birth_date=@date,
                                     age=@age,
                                     phone=@phone,
                                     gender=@gender
                                 WHERE patient_id=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));
                cmd.Parameters.AddWithValue("@name", textBox2.Text);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@phone", textBox3.Text);
                cmd.Parameters.AddWithValue("@gender", radioButton1.Checked ? "Female" : "Male");

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Updated Successfully");

                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // SEARCH 
        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Enter ID");
                return;
            }

            try
            {
                con.Open();

                string query = "SELECT * FROM patients WHERE patient_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    textBox2.Text = dr["patient_name"].ToString();
                    dateTimePicker1.Value = Convert.ToDateTime(dr["birth_date"]);
                    label7.Text = dr["age"].ToString();
                    textBox3.Text = dr["phone"].ToString();

                    string gender = dr["gender"].ToString();
                    radioButton1.Checked = (gender == "Female");
                    radioButton2.Checked = (gender == "Male");
                }
                else
                {
                    MessageBox.Show("Not Found");
                }

                dr.Close();
                con.Close();

                LoadPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // GRID CLICK 
        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView.Rows[e.RowIndex];

                textBox1.Text = row.Cells["patient_id"].Value.ToString();
                textBox2.Text = row.Cells["patient_name"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["birth_date"].Value);
                label7.Text = row.Cells["age"].Value.ToString();
                textBox3.Text = row.Cells["phone"].Value.ToString();

                string gender = row.Cells["gender"].Value.ToString();
                radioButton1.Checked = (gender == "Female");
                radioButton2.Checked = (gender == "Male");
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}