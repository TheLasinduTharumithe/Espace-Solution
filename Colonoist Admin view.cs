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
    public partial class Colonoist_Admin_view : Form
    {
        int cid, numofmembers, age,contact;
        string fname, lname, sname, address, qualification, civil, gender, un, pw;

        private void txtsh_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtsh.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                ClearFormFields();  
                return;
            }

            //  search  query
            string query = @"SELECT * FROM Colonist 
                     WHERE MarsColonizationID LIKE @searchTerm 
                     OR FirstName LIKE @searchTerm 
                     OR MiddleName LIKE @searchTerm 
                     OR Surname LIKE @searchTerm 
                     OR EarthAddress LIKE @searchTerm 
                     OR Qualification LIKE @searchTerm 
                     OR CivilStatus LIKE @searchTerm 
                     OR Gender LIKE @searchTerm";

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
                        // fill textbox
                        if (reader.Read())
                        {
                            txtcid.Text = reader["MarsColonizationID"].ToString();
                            txtfname.Text = reader["FirstName"].ToString();
                            txtlname.Text = reader["MiddleName"].ToString();
                            txtsname.Text = reader["Surname"].ToString();
                            txtaddress.Text = reader["EarthAddress"].ToString();
                            txtqualification.Text = reader["Qualification"].ToString();
                            txtcontact.Text = reader["ContactNumber"].ToString();
                            cbcivil.Text = reader["CivilStatus"].ToString();
                            cbgender.Text = reader["Gender"].ToString();
                            txtnumofmembers.Text = reader["FamilyMembersCount"].ToString();
                            txtage.Text = reader["Age"].ToString();
                            dtpdob.Value = Convert.ToDateTime(reader["DateOfBirth"]);
                            txtun.Text = reader["Username"].ToString();
                            txtpw.Text = reader["Password"].ToString();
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Adminsdashboard ad = new Adminsdashboard();
            ad.Show();
            this.Hide();
        }

        private void btnclr_Click(object sender, EventArgs e)
        {
            ClearFormFields();
        }
        private void ClearFormFields()
        {
                // Clear text
                txtcid.Clear();
                txtnumofmembers.Clear();
                txtage.Clear();
                txtcontact.Clear();
                txtfname.Clear();
                txtlname.Clear();
                txtsname.Clear();
                txtaddress.Clear();
                txtqualification.Clear();
                txtun.Clear();
                txtpw.Clear();

                cbcivil.SelectedIndex = -1;  
                cbgender.SelectedIndex = -1;  

                
                dtpdob.Value = DateTime.Today;

        }
        private void btndlt_Click(object sender, EventArgs e)
        {
            
            if (int.TryParse(txtcid.Text, out cid))
            {
                // Cdelete massege box action
                var confirmResult = MessageBox.Show("Are you sure you want to delete this colonist?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    // SQL delete colonist  
                    string query = "DELETE FROM Colonist WHERE MarsColonizationID = @cid";

                    using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                    {
                        try
                        {
                            con.Open();

                            //  delete query
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@cid", cid);

                                // Execute delete 
                                int rowsAffected = cmd.ExecuteNonQuery();

                                
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Colonist deleted successfully!");
                                    LoadGridData();  
                                }
                                else
                                {
                                    MessageBox.Show("Colonist not found.");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric value for CID.");
            }
        }

        private void btnud_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtcid.Text, out cid) &&
                int.TryParse(txtnumofmembers.Text, out numofmembers) &&
                int.TryParse(txtage.Text, out age) &&
                int.TryParse(txtcontact.Text, out contact))
            {
                fname = txtfname.Text;
                lname = txtlname.Text;
                sname = txtsname.Text;
                address = txtaddress.Text;
                qualification = txtqualification.Text;
                civil = cbcivil.Text;
                gender = cbgender.Text;
                dob = dtpdob.Value;
                un = txtun.Text;
                pw = txtpw.Text;

                // SQL query update colonist
                string query = @"UPDATE Colonist 
                         SET FirstName = @fname, MiddleName = @lname, Surname = @sname, EarthAddress = @address,
                             Qualification = @qualification, ContactNumber = @contact, CivilStatus = @civil, 
                             Gender = @gender, FamilyMembersCount = @numofmembers, Age = @age, DateOfBirth = @dob, 
                             Username = @un, Password = @pw
                         WHERE MarsColonizationID = @cid";

                // Using  connection update data
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                {
                    try
                    {
                        con.Open();

                        // Using SqlCommand execute update query
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            // Setting parameters with user input
                            cmd.Parameters.AddWithValue("@cid", cid);
                            cmd.Parameters.AddWithValue("@fname", fname);
                            cmd.Parameters.AddWithValue("@lname", lname);
                            cmd.Parameters.AddWithValue("@sname", sname);
                            cmd.Parameters.AddWithValue("@address", address);
                            cmd.Parameters.AddWithValue("@qualification", qualification);
                            cmd.Parameters.AddWithValue("@contact", contact);
                            cmd.Parameters.AddWithValue("@civil", civil);
                            cmd.Parameters.AddWithValue("@gender", gender);
                            cmd.Parameters.AddWithValue("@numofmembers", numofmembers);
                            cmd.Parameters.AddWithValue("@age", age);
                            cmd.Parameters.AddWithValue("@dob", dob);
                            cmd.Parameters.AddWithValue("@un", un);
                            cmd.Parameters.AddWithValue("@pw", pw);

                            // Executing update command
                            int rowsAffected = cmd.ExecuteNonQuery();

                            // Showing success or failure message
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Colonist details updated successfully!");
                                LoadGridData();  
                            }
                            else
                            {
                                MessageBox.Show("Failed to update colonist details.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for CID, Number of Members, Age, and Contact.");
            }
            LoadGridData();
        }

        DateTime dob;
        
        SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");


        public Colonoist_Admin_view()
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

                string query = "SELECT * FROM Colonist";


                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();


                da.Fill(dt);

                dgvcr.DataSource = dt;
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

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        
        private void btnrg_Click(object sender, EventArgs e)
        {       
            // Load  data 
            if (int.TryParse(txtcid.Text, out cid) &&
                int.TryParse(txtnumofmembers.Text, out numofmembers) &&
                int.TryParse(txtage.Text, out age) &&
                int.TryParse(txtcontact.Text, out contact))
            {
                fname = txtfname.Text;
                lname = txtlname.Text;
                sname = txtsname.Text;
                address = txtaddress.Text;
                qualification = txtqualification.Text;
                civil = cbcivil.Text;
                gender = cbgender.Text;
                dob = dtpdob.Value;
                un = txtun.Text;
                pw = txtpw.Text;

                // SQL query insert data into Colonist table
                string query = @"INSERT INTO Colonist (MarsColonizationID, FirstName, MiddleName, Surname, EarthAddress, Qualification, ContactNumber, CivilStatus, Gender, FamilyMembersCount, Age, DateOfBirth, Username, Password)
                         VALUES (@cid, @fname, @lname, @sname, @address, @qualification, @contact, @civil, @gender, @numofmembers, @age, @dob, @un, @pw)";

                // Using the existing connection to insert data
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                {
                    try
                    {
                        con.Open();

                        // Using SqlCommand  execute the query
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            // Setting parameters with user input
                            cmd.Parameters.AddWithValue("@cid", cid);
                            cmd.Parameters.AddWithValue("@fname", fname);
                            cmd.Parameters.AddWithValue("@lname", lname);
                            cmd.Parameters.AddWithValue("@sname", sname);
                            cmd.Parameters.AddWithValue("@address", address);
                            cmd.Parameters.AddWithValue("@qualification", qualification);
                            cmd.Parameters.AddWithValue("@contact", contact);
                            cmd.Parameters.AddWithValue("@civil", civil);
                            cmd.Parameters.AddWithValue("@gender", gender);
                            cmd.Parameters.AddWithValue("@numofmembers", numofmembers);
                            cmd.Parameters.AddWithValue("@age", age);
                            cmd.Parameters.AddWithValue("@dob", dob);
                            cmd.Parameters.AddWithValue("@un", un);
                            cmd.Parameters.AddWithValue("@pw", pw);

                            // Executing insert command
                            int rowsAffected = cmd.ExecuteNonQuery();

                            // Showing success  failure message
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Colonist registered successfully!");
                                LoadGridData();  
                            }
                            else
                            {
                                MessageBox.Show("Failed to register colonist.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for CID, Number of Members, Age, and Contact.");
            }
            LoadGridData();
        }
    }
}
