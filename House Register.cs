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
    public partial class House_Register : Form
    {
        int HouseID, Squrefeet, numofrooms, colonistid, dependentid;
        DateTime returndate;

        private void btndlt_Click(object sender, EventArgs e)
        {
            try
            {
                
                HouseID = int.Parse(txtHouseID.Text); 

               
                if (HouseID <= 0)
                {
                    MessageBox.Show("House ID must be a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //  delete house
                string query = "DELETE FROM House WHERE HouseID = @HouseID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    
                    cmd.Parameters.AddWithValue("@HouseID", HouseID);

                    // Open connection 
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    // Check  delete successful
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("House deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the house. Please ensure the House ID exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please ensure that the House ID is a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        private void LoadGridData()
        {
            try
            {

                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                string query = "SELECT * FROM House";


                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();


                da.Fill(dt);

                dgvhr.DataSource = dt;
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


        private void btnclr_Click(object sender, EventArgs e)
        {
            txtHouseID.Clear();          
            txtSquareFeet.Clear();       
            txtNumOfRooms.Clear();      
            txtColonistID.Clear();       
            txtDependentID.Clear();      

            
            dateTimePickerReturnDate.Value = DateTime.Now;

            
            txtHouseID.Focus();

           
            MessageBox.Show("Fields cleared successfully.", "Clear", MessageBoxButtons.OK, MessageBoxIcon.Information);
           
        }

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void House_Register_Load(object sender, EventArgs e)
        {
            LoadGridData();
        }

        private void txtsh_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int searchHouseID;
                if (!int.TryParse(txtsh.Text, out searchHouseID) || searchHouseID <= 0)
                {
                    MessageBox.Show("Please enter a valid positive House ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "SELECT * FROM House WHERE HouseID = @HouseID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@HouseID", searchHouseID);

                    // Open connection
                    conn.Open();

                    //  read data
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // retrieved data
                            txtHouseID.Text = reader["HouseID"].ToString();
                            txtSquareFeet.Text = reader["SquareFeet"].ToString();
                            txtNumOfRooms.Text = reader["NumOfRooms"].ToString();
                            txtColonistID.Text = reader["ColonistID"].ToString();
                            txtDependentID.Text = reader["DependentID"].ToString();
                            dateTimePickerReturnDate.Value = Convert.ToDateTime(reader["ReturnDate"]);
                        }
                        else
                        {
                            MessageBox.Show("House not found with the specified House ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            login_Form.Show();
            this.Hide();
        }

        private void btnud_Click(object sender, EventArgs e)
        {
            try
            {
                HouseID = int.Parse(txtHouseID.Text);         
                Squrefeet = int.Parse(txtSquareFeet.Text);    
                numofrooms = int.Parse(txtNumOfRooms.Text);   
                colonistid = int.Parse(txtColonistID.Text);  
                dependentid = int.Parse(txtDependentID.Text); 

                returndate = dateTimePickerReturnDate.Value;

                if
                    (HouseID <= 0 || Squrefeet <= 0 || numofrooms <= 0 || colonistid <= 0 || dependentid <= 0)
                {
                    MessageBox.Show("All IDs and numeric values must be positive numbers.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //  update house data 
                string query = "UPDATE House SET SquareFeet = @SquareFeet, NumOfRooms = @NumOfRooms, ColonistID = @ColonistID, DependentID = @DependentID, ReturnDate = @ReturnDate WHERE HouseID = @HouseID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    
                    cmd.Parameters.AddWithValue("@SquareFeet", Squrefeet);
                    cmd.Parameters.AddWithValue("@NumOfRooms", numofrooms);
                    cmd.Parameters.AddWithValue("@ColonistID", colonistid);
                    cmd.Parameters.AddWithValue("@DependentID", dependentid);
                    cmd.Parameters.AddWithValue("@ReturnDate", returndate);
                    cmd.Parameters.AddWithValue("@HouseID", HouseID);

                    // Open connection
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    // Check update successful
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("House updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update the house. Please ensure the House ID exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please ensure that all IDs and numeric fields are valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void btnrg_Click(object sender, EventArgs e)
        {
            try
            {
              
                HouseID = int.Parse(txtHouseID.Text);         
                Squrefeet = int.Parse(txtSquareFeet.Text);    
                numofrooms = int.Parse(txtNumOfRooms.Text);   
                colonistid = int.Parse(txtColonistID.Text);   
                dependentid = int.Parse(txtDependentID.Text); 

                
                returndate = dateTimePickerReturnDate.Value;

               
                if (HouseID <= 0 || Squrefeet <= 0 || numofrooms <= 0 || colonistid <= 0 || dependentid <= 0)
                {
                    MessageBox.Show("All IDs and numeric values must be positive numbers.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //  insert house 
                string query = "INSERT INTO House (HouseID, SquareFeet, NumOfRooms, ColonistID, DependentID, ReturnDate) VALUES (@HouseID, @SquareFeet, @NumOfRooms, @ColonistID, @DependentID, @ReturnDate)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    
                    cmd.Parameters.AddWithValue("@HouseID", HouseID);
                    cmd.Parameters.AddWithValue("@SquareFeet", Squrefeet);
                    cmd.Parameters.AddWithValue("@NumOfRooms", numofrooms);
                    cmd.Parameters.AddWithValue("@ColonistID", colonistid);
                    cmd.Parameters.AddWithValue("@DependentID", dependentid);
                    cmd.Parameters.AddWithValue("@ReturnDate", returndate);

                    // Open connection 
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    // Check insert successful
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("House registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to register the house. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please ensure that all IDs and numeric fields are valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        // connection string 
        SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");

        public House_Register()
        {
            InitializeComponent();
        }
    } 
}






