using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
    public partial class Colonist_Register : Form
    {
        string fname, Lname, Sname, address, qualification, contact, civil, gender, un, pw;
        int id, members, age;
        DateTime dob;


        SqlConnection conn = new SqlConnection(@"Data Source=msi\sqlexpress;Initial Catalog=MarsColonyDB;Integrated Security=True");

        public Colonist_Register()
        {
            InitializeComponent();
            GenerateColonistID();
        }
        private void GenerateColonistID()
        {
            try
            {
                string query = "SELECT ISNULL(MAX(MarsColonizationID), 0) + 1 FROM Colonist";

                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Execute query , retrieve next ID
                        int nextID = Convert.ToInt32(cmd.ExecuteScalar());

                        txtid.Text = nextID.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                // display error message
                MessageBox.Show("Error generating Colonist ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Loaddata()
        {
            if (int.TryParse(txtid.Text, out id) &&
                int.TryParse(txtmembers.Text, out members) &&
                int.TryParse(txtage.Text, out age))
            {
                fname = txtfname.Text;                
                Lname = txtmname.Text;                
                Sname = txtsname.Text;                
                address = txtaddress.Text;            
                qualification = txtqualification.Text; 
                contact = txtcontact.Text;           
                civil = cbcivil.Text;                
                gender = cbgender.Text;               
                dob = dtpdob.Value;                   
                un = txtun.Text;                
                pw = txtpw.Text;                      
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for ID, Members, and Age.");
            }
        }

        
        private void btnrg_Click(object sender, EventArgs e)
        {
            Loaddata();

            if (string.IsNullOrWhiteSpace(txtid.Text))
            {
                MessageBox.Show("Colonist ID was not generated. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            id = int.Parse(txtid.Text); // auto-generate ID

            string query = @"INSERT INTO Colonist (MarsColonizationID, FirstName, MiddleName, Surname, EarthAddress, Qualification, ContactNumber, CivilStatus, Gender, FamilyMembersCount, Age, DateOfBirth, Username, Password)
                     VALUES (@id, @fname, @Lname, @Sname, @address, @qualification, @contact, @civil, @gender, @members, @age, @dob, @un, @pw)";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@fname", fname);
                        cmd.Parameters.AddWithValue("@Lname", Lname);
                        cmd.Parameters.AddWithValue("@Sname", Sname);
                        cmd.Parameters.AddWithValue("@address", address);
                        cmd.Parameters.AddWithValue("@qualification", qualification);
                        cmd.Parameters.AddWithValue("@contact", contact);
                        cmd.Parameters.AddWithValue("@civil", civil);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@members", members);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@dob", dob);
                        cmd.Parameters.AddWithValue("@un", un);
                        cmd.Parameters.AddWithValue("@pw", pw);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Colonist registered successfully!");
                            GenerateColonistID(); 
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

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Login_Form lf = new Login_Form();
            lf.Show();
            this.Hide();
        }
    }
}
