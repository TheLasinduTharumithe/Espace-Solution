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
    public partial class Trip_Register : Form
    {
        int TripId, Jetcode;
        DateTime Returndate, Launchdate;
        // connection string 
        SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");

        private void btnrg_Click(object sender, EventArgs e)
        {
            
            try
            {
                //Load data
                TripId = int.Parse(txtTripId.Text); 
                Jetcode = int.Parse(txtJetCode.Text); 
                Launchdate = dtpld.Value; 
                Returndate = dtprd.Value; 

               
                if (TripId <= 0 || Jetcode <= 0)
                {
                    MessageBox.Show("Trip ID and Jet Code must be positive numbers.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (Launchdate >= Returndate)
                {
                    MessageBox.Show("Launch Date must be before Return Date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // insert trip 
                string query = "INSERT INTO Trip (TripId, JetCode, LaunchDate, ReturnDate) VALUES (@TripId, @JetCode, @LaunchDate, @ReturnDate)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                   
                    cmd.Parameters.AddWithValue("@TripId", TripId);
                    cmd.Parameters.AddWithValue("@JetCode", Jetcode);
                    cmd.Parameters.AddWithValue("@LaunchDate", Launchdate);
                    cmd.Parameters.AddWithValue("@ReturnDate", Returndate);

                    // Open connection 
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    // Check
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Trip registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to register the trip. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please ensure that Trip ID and Jet Code are valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadGridData();
        }

        private void btnud_Click(object sender, EventArgs e)
        {
            
            try
            {
                //load data
                TripId = int.Parse(txtTripId.Text);
                Jetcode = int.Parse(txtJetCode.Text); 
                Launchdate = dtpld.Value; 
                Returndate = dtprd.Value;

               
                if (TripId <= 0 || Jetcode <= 0)
                {
                    MessageBox.Show("Trip ID and Jet Code must be positive numbers.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (Launchdate >= Returndate)
                {
                    MessageBox.Show("Launch Date must be before Return Date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // update trip 
                string query = "UPDATE Trip SET JetCode = @JetCode, LaunchDate = @LaunchDate, ReturnDate = @ReturnDate WHERE TripId = @TripId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    
                    cmd.Parameters.AddWithValue("@TripId", TripId);
                    cmd.Parameters.AddWithValue("@JetCode", Jetcode);
                    cmd.Parameters.AddWithValue("@LaunchDate", Launchdate);
                    cmd.Parameters.AddWithValue("@ReturnDate", Returndate);

                    // Open connection 
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    // Check 
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Trip updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update the trip. Trip ID may not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please ensure that Trip ID and Jet Code are valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadGridData();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                
                TripId = int.Parse(txtTripId.Text); 

               
                if (TripId <= 0)
                {
                    MessageBox.Show("Trip ID must be a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

               
                DialogResult confirmResult = MessageBox.Show("Are you sure you want to delete this trip?",
                                                             "Confirm Delete",
                                                             MessageBoxButtons.YesNo,
                                                             MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    
                    string query = "DELETE FROM Trip WHERE TripId = @TripId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                       
                        cmd.Parameters.AddWithValue("@TripId", TripId);

                        // Open connection 
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                       
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Trip deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete the trip. Trip ID may not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please ensure that Trip ID is a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadGridData();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            try
            {
                
                txtTripId.Clear();  
                txtJetCode.Clear(); 

                
                dtpld.Value = DateTime.Now; 
                dtprd.Value = DateTime.Now; 

                

                MessageBox.Show("Form cleared successfully!", "Clear Form", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadGridData();
        }

        public Trip_Register()
        {
            InitializeComponent();
        }

        private void Trip_Register_Load(object sender, EventArgs e)
        {
            LoadGridData();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            login_Form.Show();
            this.Hide();
        }

        private void txtsh_TextChanged(object sender, EventArgs e)
        {
            
            if (!string.IsNullOrWhiteSpace(txtsh.Text))
            {
                try
                {
                    // Open connection
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    string query = "SELECT * FROM Trip WHERE TripId = @TripId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TripId", txtsh.Text.Trim());

                    //  query and read data
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        //  retrieved data
                        txtTripId.Text = reader["TripId"].ToString();
                        txtJetCode.Text = reader["JetCode"].ToString();
                        dtpld.Value = Convert.ToDateTime(reader["LaunchDate"]);
                        dtprd.Value = Convert.ToDateTime(reader["ReturnDate"]);
                    }
                    else
                    {
                        ClearFormFields();
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while searching: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    //close connection
                    if (conn.State == ConnectionState.Open)
                    {
                        conn.Close();
                    }
                }
            }
            else
            {
                ClearFormFields();
            }
        }

        private void LoadGridData()
        {
            try
            {

                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                string query = "SELECT * FROM Trip";


                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();


                da.Fill(dt);

                dgvtrip.DataSource = dt;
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

        private void ClearFormFields()
        {
            txtTripId.Clear();
            txtJetCode.Clear();
            dtpld.Value = DateTime.Now;
            dtprd.Value = DateTime.Now;
        }
        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
    }
}
