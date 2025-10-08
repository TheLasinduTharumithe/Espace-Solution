using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Espace_Solution
{
    public partial class Pilot_Register : Form
    {
        string name, qualification, designation, spaceHours, username, password;
        int id;

        // Connection string 
        SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");

        public Pilot_Register()
        {
            InitializeComponent();
        }

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnud_Click(object sender, EventArgs e)
        {
            LoadData();

            // Update Pilot table
            string query = @"UPDATE Astronomer 
                             SET Name = @name, Qualification = @qualification, 
                                 Designation = @designation, SpaceHours = @spaceHours, 
                                 Username = @username, Password = @password
                             WHERE AstronomerID = @id";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@qualification", qualification);
                        cmd.Parameters.AddWithValue("@designation", designation);
                        cmd.Parameters.AddWithValue("@spaceHours", spaceHours);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        MessageBox.Show(rowsAffected > 0 ? "Pilot updated successfully!" : "Failed to update pilot.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
            LoadGridData();
        }

        private void btndlt_Click(object sender, EventArgs e)
        {
            LoadData();

            string query = "DELETE FROM Astronomer WHERE AstronomerID = @id";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        MessageBox.Show(rowsAffected > 0 ? "Pilot deleted successfully!" : "Failed to delete pilot. AstronomerID not found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
            LoadGridData();
        }

        private void btnclr_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtname.Clear();
            txtqualification.Clear();
            txtdesignatin.Clear();
            txtsh.Clear();
            txtun.Clear();
            txtpw.Clear();

            txtid.Focus();
            MessageBox.Show("Form cleared!");
            LoadGridData();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Login_Form lf = new Login_Form();
            lf.Show();
            this.Hide();
        }

        private void Pilot_Register_Load(object sender, EventArgs e)
        {
            LoadGridData();
        }

        private void LoadGridData()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                string query = "SELECT * FROM Astronomer";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvpilot.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void txtsch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(txtsch.Text, out int searchID) && searchID > 0)
                {
                    string query = "SELECT * FROM Astronomer WHERE AstronomerID = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", searchID);
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtid.Text = reader["AstronomerID"].ToString();
                                txtname.Text = reader["Name"].ToString();
                                txtqualification.Text = reader["Qualifications"].ToString();
                                txtdesignatin.Text = reader["Designation"].ToString();
                                txtsh.Text = reader["SpaceHours"].ToString();
                                txtun.Text = reader["Username"].ToString();
                                txtpw.Text = reader["Password"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No pilot found with the specified Astronomer ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid Astronomer ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void LoadData()
        {
            id = int.Parse(txtid.Text);
            name = txtname.Text;
            qualification = txtqualification.Text;
            designation = txtdesignatin.Text;
            spaceHours = txtsh.Text;
            username = txtid.Text;
            password = txtpw.Text;
        }

        private void btnrg_Click(object sender, EventArgs e)
        {
            LoadData();

            string query = @"INSERT INTO Astronomer (AstronomerID, Name, Qualifications, Designation, SpaceHours, Username, Password)
                             VALUES (@id, @name, @qualification, @designation, @spaceHours, @username, @password)";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@qualification", qualification);
                        cmd.Parameters.AddWithValue("@designation", designation);
                        cmd.Parameters.AddWithValue("@spaceHours", spaceHours);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        MessageBox.Show(rowsAffected > 0 ? "Pilot registered successfully!" : "Failed to register pilot.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
            LoadGridData();
        }
    }
}
