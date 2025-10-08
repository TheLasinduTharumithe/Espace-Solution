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

using System;
using System.Data.SqlClient;  
using System.Windows.Forms;

namespace Espace_Solution
{
    public partial class Job_Register : Form
    {
        int jobid;
        string jobfield, description;

        SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");

        public Job_Register()
        {
            InitializeComponent();
        }

        
        private void Loaddata()
        {
            jobid = int.Parse(txtjobid.Text);  
            jobfield = txtjobfield.Text;       
            description = txtdescription.Text; 
        }

       
        private void btnrg_Click(object sender, EventArgs e)
        {
            Loaddata();

            // insert Job table
            string query = "INSERT INTO Job (JobID, JobTitle, Description) VALUES (@jobid, @jobTitle, @description)";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    // Open connection
                    con.Open();

                   
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@jobid", jobid);
                        cmd.Parameters.AddWithValue("@jobTitle", jobfield);
                        cmd.Parameters.AddWithValue("@description", description);

                        // Execute query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Job registered successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to register job.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
            LoadGridData();
        }

        private void btnudt_Click(object sender, EventArgs e)
        {
            Loaddata();

            // update Job table
            string query = "UPDATE Job SET JobTitle = @jobTitle, Description = @description WHERE JobID = @jobid";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    // Open connection
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@jobid", jobid);
                        cmd.Parameters.AddWithValue("@jobTitle", jobfield);
                        cmd.Parameters.AddWithValue("@description", description);

                        // Execute query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Job updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Job update failed.");
                        }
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
            Loaddata();

            //  delete Job table
            string query = "DELETE FROM Job WHERE JobID = @jobid";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    // Open connection
                    con.Open();

                   
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                     
                        cmd.Parameters.AddWithValue("@jobid", jobid);

                        // Execute query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Job deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Job not found or failed to delete.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
            LoadGridData();
        }

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoadGridData()
        {
            try
            {

                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                string query = "SELECT * FROM Job ";


                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();


                da.Fill(dt);

                dgvjob.DataSource = dt;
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

        private void Job_Register_Load(object sender, EventArgs e)
        {
            LoadGridData();
        }

        private void txtsh_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtjobid.Text, out int searchJobID) || searchJobID <= 0)
                {
                    MessageBox.Show("Please enter a valid positive Job ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // select query
                string query = "SELECT * FROM Job WHERE JobID = @jobid";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@jobid", searchJobID);

                    // Open  connection
                    conn.Open();

                    // read  data
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            
                            txtjobid.Text = reader["JobID"].ToString();
                            txtjobfield.Text = reader["JobTitle"].ToString();
                            txtdescription.Text = reader["Description"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Job not found with the specified Job ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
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
                // connection  closed
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void pbback_Click(object sender, EventArgs e)
        {
           Login_Form lf = new Login_Form();
            lf.Show();
            this.Hide();
        }

        private void btnclr_Click(object sender, EventArgs e)
        {
            txtjobid.Clear();        
            txtjobfield.Clear();     
            txtdescription.Clear();  
        }
    }
}

