using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace dentist_system.forms
{
    public partial class medicalrecords : Form
    {
        SqlConnection conn = new SqlConnection(
                 "Data Source=Anwar\\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;TrustServerCertificate=true"
             );
        public medicalrecords()
        {
            InitializeComponent();
            this.Load += medicalrecords_Load;
        }

        private void medicalrecords_Load(object sender, EventArgs e)
        {
            LoadPatientNames();
            LoadMedicalRecords();
            dateTimePicker1.Value = DateTime.Now;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        private void LoadPatientNames()
        {
            try
            {
                string query = "SELECT patient_id, patient_name FROM patients";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = null;
                comboBox1.DisplayMember = "patient_name";
                comboBox1.ValueMember = "patient_id";
                comboBox1.DataSource = dt;

                comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        
        private void LoadMedicalRecords()
        {
            try
            {
                string query = @"
                SELECT p.patient_name, m.visit_date, m.diagnosis, m.treatment, m.total_cost
                FROM medical_records m
                JOIN patients p ON m.patient_id = p.patient_id";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "")
            {
                MessageBox.Show("Select patient");
                return;
            }

            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter diagnosis");
                return;
            }

            decimal cost;
            if (!decimal.TryParse(textBox3.Text, out cost))
            {
                MessageBox.Show("Invalid cost");
                return;
            }

            try
            {
                conn.Open();

                int id = Convert.ToInt32(comboBox1.SelectedValue);

                SqlCommand cmd = new SqlCommand(@"
                INSERT INTO medical_records
                (patient_id, visit_date, diagnosis, treatment, total_cost)
                VALUES (@id, @date, @d, @t, @c)", conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@d", textBox1.Text);
                cmd.Parameters.AddWithValue("@t", textBox2.Text);
                cmd.Parameters.AddWithValue("@c", cost);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Saved");
                LoadMedicalRecords();
                ClearFields();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

       
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"
                DELETE FROM medical_records
                WHERE patient_id =
                (SELECT patient_id FROM patients WHERE patient_name=@name)", conn);

                cmd.Parameters.AddWithValue("@name", comboBox1.Text);
                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Deleted");
                LoadMedicalRecords();
                ClearFields();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

       
        private void button4_Click(object sender, EventArgs e)
        {
            decimal cost;
            if (!decimal.TryParse(textBox3.Text, out cost))
            {
                MessageBox.Show("Invalid cost");
                return;
            }

            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"
                UPDATE medical_records
                SET diagnosis=@d, treatment=@t, total_cost=@c
                WHERE patient_id =
                (SELECT patient_id FROM patients WHERE patient_name=@name)", conn);

                cmd.Parameters.AddWithValue("@name", comboBox1.Text);
                cmd.Parameters.AddWithValue("@d", textBox1.Text);
                cmd.Parameters.AddWithValue("@t", textBox2.Text);
                cmd.Parameters.AddWithValue("@c", cost);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Updated");
                LoadMedicalRecords();
                ClearFields();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxPatientId.Text))
            {
                int patientId;
                if (!int.TryParse(textBoxPatientId.Text.Trim(), out patientId))
                {
                    MessageBox.Show("Invalid patient ID");
                    return;
                }

                SearchMedicalRecordsById(patientId);
                return;
            }

            SearchMedicalRecordsByName(comboBox1.Text);
        }

     
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                comboBox1.Text = row.Cells["patient_name"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["visit_date"].Value);
                textBox1.Text = row.Cells["diagnosis"].Value.ToString();
                textBox2.Text = row.Cells["treatment"].Value.ToString();
                textBox3.Text = row.Cells["total_cost"].Value.ToString();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Home().Show();
        }

        // Clear
        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            textBoxPatientId.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            dateTimePicker1.Value = DateTime.Now;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
                return;

            int patientId;
            if (int.TryParse(comboBox1.SelectedValue.ToString(), out patientId))
            {
                textBoxPatientId.Text = patientId.ToString();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_DropDown(object sender, EventArgs e)
        {
            LoadPatientNames();
        }

        private void textBoxPatientId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                int patientId;
                if (!int.TryParse(textBoxPatientId.Text.Trim(), out patientId))
                {
                    MessageBox.Show("Invalid patient ID");
                    return;
                }

                SearchMedicalRecordsById(patientId);
            }
        }

        private void SearchMedicalRecordsByName(string name)
        {
            try
            {
                string query = @"
                SELECT p.patient_name, m.visit_date, m.diagnosis, m.treatment, m.total_cost
                FROM medical_records m
                JOIN patients p ON m.patient_id = p.patient_id
                WHERE p.patient_name LIKE @name";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@name", "%" + name + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SearchMedicalRecordsById(int patientId)
        {
            try
            {
                TrySetPatientById(patientId);

                string query = @"
                SELECT p.patient_name, m.visit_date, m.diagnosis, m.treatment, m.total_cost
                FROM medical_records m
                JOIN patients p ON m.patient_id = p.patient_id
                WHERE p.patient_id = @id";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@id", patientId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TrySetPatientById(int patientId)
        {
            try
            {
                string query = "SELECT patient_name FROM patients WHERE patient_id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", patientId);

                if (conn.State != ConnectionState.Open)
                    conn.Open();

                var name = cmd.ExecuteScalar() as string;

                if (name != null)
                {
                    if (comboBox1.DataSource != null)
                    {
                        comboBox1.SelectedValue = patientId;
                    }
                    else
                    {
                        comboBox1.Text = name;
                    }

                    textBoxPatientId.Text = patientId.ToString();
                }
                else
                {
                    comboBox1.SelectedIndex = -1;
                    MessageBox.Show("Patient not found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void medicalrecords_Load_1(object sender, EventArgs e)
        {
            
            this.patientsTableAdapter.Fill(this.clinicDBDataSet.patients);

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}