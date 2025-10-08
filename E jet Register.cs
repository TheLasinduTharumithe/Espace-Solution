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
    public partial class E_jet_Register : Form
    {
        int JetCode, passengerseats, weight, yearmade;
        string jettype, powersource, nuclearenginepower;
        //  connection string 
        SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");


        private void pbclose_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void E_jet_Register_Load(object sender, EventArgs e)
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

                string query = "SELECT * FROM EJet";


                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();


                da.Fill(dt);

                dgver.DataSource = dt;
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

        private void button2_Click(object sender, EventArgs e)
        {
            // Load JetCode 
            int jetCodeToDelete;
            if (!int.TryParse(txtEJetID.Text, out jetCodeToDelete))
            {
                MessageBox.Show("Please enter a valid E-Jet ID to delete.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //  delete from the EJet table
            string query = "DELETE FROM EJet WHERE JetCode = @jetCode";

            
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    // Open connection
                    con.Open();

                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        
                        cmd.Parameters.AddWithValue("@jetCode", jetCodeToDelete);

                        
                        int rowsAffected = cmd.ExecuteNonQuery();

                        
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("E-Jet deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete E-Jet. Please check the JetCode.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    // Close connection
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }

            LoadGridData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if
                (string.IsNullOrEmpty(txtEJetID.Text) || string.IsNullOrEmpty(txtJetType.Text) ||
                string.IsNullOrEmpty(txtPassengerSeats.Text) || string.IsNullOrEmpty(txtWeight.Text) ||
                string.IsNullOrEmpty(txtPowerSource.Text) || string.IsNullOrEmpty(txtNuclearEnginePower.Text) ||
                string.IsNullOrEmpty(txtYearMade.Text))
            {
                MessageBox.Show("Please fill all the fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadData();

            //  update E-Jet  
            string query = @"UPDATE EJet 
                     SET JetType = @jettype, 
                         PassengerSeats = @passengerseats, 
                         Weight = @weight, 
                         PowerSource = @powersource, 
                         NuclearEnginePower = @nuclearenginepower, 
                         YearMade = @yearmade
                     WHERE JetCode = @ejetid";

            //  connection string 
            SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");

            
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    // Open connection
                    con.Open();

                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ejetid", JetCode);
                        cmd.Parameters.AddWithValue("@jettype", jettype);
                        cmd.Parameters.AddWithValue("@passengerseats", passengerseats);
                        cmd.Parameters.AddWithValue("@weight", weight);
                        cmd.Parameters.AddWithValue("@powersource", powersource);
                        cmd.Parameters.AddWithValue("@nuclearenginepower", nuclearenginepower);
                        cmd.Parameters.AddWithValue("@yearmade", yearmade);

                        // Execute update query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        // Check update  successful
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("E-Jet updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to update E-Jet. Please check the JetCode.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    // Close connection
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }

           
            LoadGridData();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            // Clear 
            txtEJetID.Clear();               
            txtJetType.Text = "";            
            txtPassengerSeats.Clear();      
            txtWeight.Clear();              
            txtPowerSource.Text = "";        
            txtNuclearEnginePower.Clear();  
            txtYearMade.Clear();             

            
            txtEJetID.Focus();
        }

        private void pictureBox10_Click_1(object sender, EventArgs e)
        {
           Login_Form login_Form = new Login_Form();
            login_Form.Show();
            this.Hide();
        }

        private void txtsh_TextChanged(object sender, EventArgs e)
        {
            int searchJetCode;
            if (int.TryParse(txtsh.Text, out searchJetCode))
            {
                SearchAndFillForm(searchJetCode);
            }
        }
        private void SearchAndFillForm(int jetCode)
        {
            string query = "SELECT * FROM EJet WHERE JetCode = @JetCode";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@JetCode", jetCode);

                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtEJetID.Text = reader["JetCode"].ToString();
                            txtJetType.Text = reader["JetType"].ToString();
                            txtPassengerSeats.Text = reader["PassengerSeats"].ToString();
                            txtWeight.Text = reader["Weight"].ToString();
                            txtPowerSource.Text = reader["PowerSource"].ToString();
                            txtNuclearEnginePower.Text = reader["NuclearEnginePower"].ToString();
                            txtYearMade.Text = reader["YearMade"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("E-Jet not found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("An error occurred while searching: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private void btnrg_Click(object sender, EventArgs e)
        {
           
            LoadData();

            // insert E-Jet table
            string query = @"INSERT INTO EJet (JetCode, JetType, PassengerSeats, Weight, PowerSource, NuclearEnginePower, YearMade)
                     VALUES (@ejetid, @jettype, @passengerseats, @weight, @powersource, @nuclearenginepower, @yearmade)";

            // connection string 
            SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");

            // using SqlConnection
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    // Open connection
                    con.Open();


                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {

                        cmd.Parameters.AddWithValue("@ejetid", JetCode);
                        cmd.Parameters.AddWithValue("@jettype", jettype);
                        cmd.Parameters.AddWithValue("@passengerseats", passengerseats);
                        cmd.Parameters.AddWithValue("@weight", weight);
                        cmd.Parameters.AddWithValue("@powersource", powersource);
                        cmd.Parameters.AddWithValue("@nuclearenginepower", nuclearenginepower);
                        cmd.Parameters.AddWithValue("@yearmade", yearmade);

                       
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("E-Jet registered successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to register E-Jet.");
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
        private void LoadData()
        {
            JetCode = int.Parse(txtEJetID.Text);               
            jettype = txtJetType.Text;                        
            passengerseats = int.Parse(txtPassengerSeats.Text); 
            weight = int.Parse(txtWeight.Text);               
            powersource = txtPowerSource.Text;                
            nuclearenginepower = txtNuclearEnginePower.Text; 
            yearmade = int.Parse(txtYearMade.Text);           
        }
        public E_jet_Register()
        {
            InitializeComponent();
        }

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Login_Form lf   = new Login_Form();
            lf.Show();
            this.Hide();
        }
    }

}
