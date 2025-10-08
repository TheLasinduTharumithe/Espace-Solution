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
using System.Xml.Linq;

namespace Espace_Solution
{
    public partial class Dependent_Register : Form
    {
        int dependentid, colonistid, age;
        DateTime dob;
        string name, gender;
        // connection string 
        SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");

        private void Dependent_Register_Load(object sender, EventArgs e)
        {
            
        }

        private void btnud_Click(object sender, EventArgs e)
        {
            try
            {

                dependentid = int.Parse(txtDependentID.Text);
                colonistid = int.Parse(txtColonistID.Text);     
                name = txtName.Text;                            
                gender = cmbGender.SelectedItem.ToString();    
                age = int.Parse(txtAge.Text);                   
                dob = dtpDOB.Value;                             

                if 
                    (dependentid <= 0 || colonistid <= 0 || age <= 0 || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(gender))
                {
                    MessageBox.Show("All fields must be filled with valid values.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //  update dependent data 
                string query = "UPDATE Dependent SET ColonistID = @ColonistID, Name = @Name, Gender = @Gender, Age = @Age, DOB = @DOB WHERE DependentID = @DependentID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ColonistID", colonistid);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@DOB", dob);
                    cmd.Parameters.AddWithValue("@DependentID", dependentid);  

                    // Open connection 
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    // Check update successful
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Dependent updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update the dependent. Please ensure the Dependent ID exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please ensure that all numeric fields are valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                LoadGridData();  
            }
        }

        private void btndlt_Click(object sender, EventArgs e)
        {
            try
            {

                dependentid = int.Parse(txtDependentID.Text);  

                if (dependentid <= 0)
                {
                    MessageBox.Show("Please enter a valid Dependent ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Confirm deleting
                DialogResult confirmResult = MessageBox.Show("Are you sure you want to delete this dependent?",
                                                             "Confirm Delete",
                                                             MessageBoxButtons.YesNo,
                                                             MessageBoxIcon.Warning);
                if (confirmResult == DialogResult.Yes)
                {
                    //  delete dependent 
                    string query = "DELETE FROM Dependent WHERE DependentID = @DependentID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DependentID", dependentid);

                        // Open connection 
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        // Check if delete successful
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Dependent deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete the dependent. Please ensure the Dependent ID exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please ensure that Dependent ID is a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                LoadGridData();  
            }
        }

        private void btnclr_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFormFields();




                MessageBox.Show("Form cleared successfully!", "Clear", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while clearing the form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Colonist_Dashbord cd    = new Colonist_Dashbord();
            cd.Show(); 
            this.Hide();
        }

        private void txtsh_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtsh.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                ClearFormFields(); 
                return;
            }

            string query = @"SELECT * FROM Dependent 
                     WHERE DependentID LIKE @searchTerm 
                     OR ColonistID LIKE @searchTerm 
                     OR Name LIKE @searchTerm 
                     OR Gender LIKE @searchTerm 
                     OR Age LIKE @searchTerm";

            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        //  fill  data
                        if (reader.Read())
                        {
                            txtDependentID.Text = reader["DependentID"].ToString();
                            txtColonistID.Text = reader["ColonistID"].ToString();
                            txtName.Text = reader["Name"].ToString();
                            cmbGender.Text = reader["Gender"].ToString();
                            txtAge.Text = reader["Age"].ToString();
                            dtpDOB.Value = Convert.ToDateTime(reader["DOB"]);
                        }
                        else
                        {
                            ClearFormFields(); 
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtDependentID.Clear();
            txtColonistID.Clear();
            txtName.Clear();
            cmbGender.SelectedIndex = -1;
            txtAge.Clear();
            dtpDOB.Value = DateTime.Now;
        }

        public Dependent_Register()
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

                string query = "SELECT * FROM Dependent";


                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();


                da.Fill(dt);

                dgvdr.DataSource = dt;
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


        private void btnrg_Click(object sender, EventArgs e)
        {
            try
            {
               
                dependentid = int.Parse(txtDependentID.Text);  
                colonistid = int.Parse(txtColonistID.Text);    
                name = txtName.Text;                            
                gender = cmbGender.SelectedItem.ToString();     
                age = int.Parse(txtAge.Text);                   
                dob = dtpDOB.Value;                            

               
                if (dependentid <= 0 || colonistid <= 0 || age <= 0 || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(gender))
                {
                    MessageBox.Show("All fields must be filled with valid values.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //  insert dependent 
                string query = "INSERT INTO Dependent (DependentID, ColonistID, Name, Gender, Age,DOB ) VALUES (@DependentID, @ColonistID, @Name, @Gender, @Age, @DOB)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                   
                    cmd.Parameters.AddWithValue("@DependentID", dependentid);
                    cmd.Parameters.AddWithValue("@ColonistID", colonistid);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@DOB", dob);

                    // Open connection
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Dependent registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to register the dependent. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please ensure that all numeric fields are valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
    }
}
