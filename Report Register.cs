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

namespace Espace_Solution
{
    public partial class Report_Register : Form
    {
        int reportid,adminid;
        string reportname,description;
        DateTime generatedate;
        // connection string 
        SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");


        public Report_Register()
        {
            InitializeComponent();
        }

        private void LoadGridData()
        {
            try
            {

                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                string query = "SELECT * FROM Report";


                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();


                da.Fill(dt);

                dgvrr.DataSource = dt;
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

        private void Report_Register_Load(object sender, EventArgs e)
        {
            LoadGridData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                
                reportid = int.Parse(txtReportID.Text);  
                adminid = int.Parse(txtadminid.Text);    
                reportname = txtReportName.Text;         
                description = txtDescription.Text;       
                generatedate = DateTime.Parse(dtGenerateDate.Text);  

               
                if (string.IsNullOrWhiteSpace(reportname) || string.IsNullOrWhiteSpace(description))
                {
                    MessageBox.Show("Please fill in all the required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //  update Report table
                string query = "UPDATE Report " +
                               "SET AdminID = @AdminID, ReportName = @ReportName, Description = @Description, GenerateDate = @GenerateDate " +
                               "WHERE ReportID = @ReportID";

                
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                   
                    cmd.Parameters.AddWithValue("@ReportID", reportid);
                    cmd.Parameters.AddWithValue("@AdminID", adminid);
                    cmd.Parameters.AddWithValue("@ReportName", reportname);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@GenerateDate", generatedate);

                    // Open connection
                    conn.Open();

                  
                    int result = cmd.ExecuteNonQuery();

                    
                    if (result > 0)
                    {
                        MessageBox.Show("Report updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFormFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update the report. Please check the ReportID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Close connection 
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

            
            LoadGridData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                
                reportid = int.Parse(txtReportID.Text);  

                
                if (reportid <= 0)
                {
                    MessageBox.Show("Please enter a valid ReportID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                
                DialogResult confirmResult = MessageBox.Show("Are you sure you want to delete this report?",
                                                             "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.No)
                {
                    return;  
                }

                //  delete report table 
                string query = "DELETE FROM Report WHERE ReportID = @ReportID";

               
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    
                    cmd.Parameters.AddWithValue("@ReportID", reportid);

                    // Open connection
                    conn.Open();

                    
                    int result = cmd.ExecuteNonQuery();

                   
                    if (result > 0)
                    {
                        MessageBox.Show("Report deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                       
                        ClearFormFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the report. Please check the ReportID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Close connection
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

            
            LoadGridData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
            txtReportID.Clear();
            txtadminid.Clear();
            txtReportName.Clear();
            txtDescription.Clear();
            dtGenerateDate.ResetText();

            
            dgvrr.ClearSelection();
        }

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtsh_TextChanged(object sender, EventArgs e)
        {
            
            if (int.TryParse(txtsh.Text, out int searchReportID))
            {
                string query = "SELECT * FROM Report WHERE ReportID = @ReportID";

                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            // Add parameter ReportID
                            cmd.Parameters.AddWithValue("@ReportID", searchReportID);
                            con.Open();

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Fill data retrieved
                                    txtReportID.Text = reader["ReportID"].ToString();
                                    txtadminid.Text = reader["AdminID"].ToString();
                                    txtReportName.Text = reader["ReportName"].ToString();
                                    txtDescription.Text = reader["Description"].ToString();
                                    dtGenerateDate.Text = reader["GenerateDate"].ToString();
                                }
                                else
                                {
                                    ClearFormFields();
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
                }
            }
            else
            {
                ClearFormFields();
            }
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Adminsdashboard adminsdashboard = new Adminsdashboard();
            adminsdashboard.Show();
            this.Hide();
        }

        private void btnrg_Click(object sender, EventArgs e)
        {
            try
            {
                //Load data
                reportid = int.Parse(txtReportID.Text);  
                adminid = int.Parse(txtadminid.Text);   
                reportname = txtReportName.Text;         
                description = txtDescription.Text;       
                generatedate = DateTime.Parse(dtGenerateDate.Text);  

               
                if (string.IsNullOrWhiteSpace(reportname) || string.IsNullOrWhiteSpace(description))
                {
                    MessageBox.Show("Please fill in all the required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // insert Report table
                string query = "INSERT INTO Report (ReportID, AdminID, ReportName, Description, GenerateDate) " +
                               "VALUES (@ReportID, @AdminID, @ReportName, @Description, @GenerateDate)";

                
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    
                    cmd.Parameters.AddWithValue("@ReportID", reportid);
                    cmd.Parameters.AddWithValue("@AdminID", adminid);
                    cmd.Parameters.AddWithValue("@ReportName", reportname);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@GenerateDate", generatedate);

                    // Open connection
                    conn.Open();

                    
                    int result = cmd.ExecuteNonQuery();

                    
                    if (result > 0)
                    {
                        MessageBox.Show("Report registered successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFormFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to register the report.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Close connection 
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            LoadGridData();
        }

        
        private void ClearFormFields()
        {
            txtReportID.Clear();
            txtadminid.Clear();
            txtReportName.Clear();
            txtDescription.Clear();
            dtGenerateDate.ResetText();
        }
    }
}
