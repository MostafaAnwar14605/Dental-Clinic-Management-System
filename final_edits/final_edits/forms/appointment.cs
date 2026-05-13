using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace dentist_system.forms
{
    public partial class appointment : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Anwar\\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;TrustServerCertificate=true");

        public appointment()
        {
            InitializeComponent();
        }

        // LOAD 
        private void appointment_Load(object sender, EventArgs e)
        {
            LoadAppointments();
            LoadPatientNames();
            GenerateID();

            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;

            comboBox2.Items.Clear();
            comboBox2.Items.Add("Scheduled");
            comboBox2.Items.Add("Completed");
            comboBox2.Items.Add("Cancelled");
            comboBox2.SelectedIndex = 0;
        }

        //  AUTO ID 
        private void GenerateID()
        {
            try
            {
                con.Open();
                string query = "SELECT ISNULL(MAX(appointment_id),0) + 1 FROM appointments";
                SqlCommand cmd = new SqlCommand(query, con);

                int id = (int)cmd.ExecuteScalar();
                textBox2.Text = id.ToString();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // LOAD PATIENTS 
        private void LoadPatientNames()
        {
            try
            {
                string query = "SELECT patient_id, patient_name FROM patients";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "patient_name";
                comboBox1.ValueMember = "patient_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // LOAD APPOINTMENTS 
        private void LoadAppointments()
        {
            try
            {
                string query = @"SELECT a.appointment_id, p.patient_name,
                                a.appointment_date, a.appointment_time,
                                a.status, a.notes
                                FROM appointments a
                                INNER JOIN patients p ON a.patient_id = p.patient_id";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // CLEAR 
        private void ClearFields()
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = 0;
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
        }

        //  BOOK 
        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select patient");
                return;
            }

            try
            {
                con.Open();

                string query = @"INSERT INTO appointments
                (patient_id, appointment_date, appointment_time, status, notes)
                VALUES (@id,@date,@time,@status,@notes)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", comboBox1.SelectedValue);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@time", dateTimePicker2.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@status", comboBox2.Text);
                cmd.Parameters.AddWithValue("@notes", textBox1.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Appointment Booked Successfully");

                LoadAppointments();
                ClearFields();
                GenerateID();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // DELETE
        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select appointment first");
                return;
            }

            try
            {
                con.Open();

                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["appointment_id"].Value);

                string query = "DELETE FROM appointments WHERE appointment_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                int rows = cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show(rows > 0 ? "Deleted Successfully" : "ID not found");

                LoadAppointments();
                ClearFields();
                GenerateID();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        //  SEARCH 
        private void button7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Enter appointment ID");
                return;
            }

            try
            {
                string query = @"SELECT a.appointment_id, p.patient_name,
                                a.appointment_date, a.appointment_time,
                                a.status, a.notes
                                FROM appointments a
                                INNER JOIN patients p ON a.patient_id = p.patient_id
                                WHERE a.appointment_id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", int.Parse(textBox2.Text));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                if (dt.Rows.Count == 0)
                    MessageBox.Show("No appointment found");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // GRID CLICK 
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox2.Text = row.Cells["appointment_id"].Value.ToString();
                comboBox1.Text = row.Cells["patient_name"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["appointment_date"].Value);
                dateTimePicker2.Value = Convert.ToDateTime(row.Cells["appointment_time"].Value);
                comboBox2.Text = row.Cells["status"].Value.ToString();
                textBox1.Text = row.Cells["notes"].Value.ToString();
            }
        }

        // BACK 
        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            forms.Home f = new forms.Home();
            f.Show();
        }

        // EXIT 
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}