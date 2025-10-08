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
    public partial class Login_Form : Form
    {
        string un, pw, role;
        //  Sql connection
        SqlConnection conn = new SqlConnection(@"Data Source=MSI\SQLEXPRESS;Initial Catalog=MarsColonyDB;Integrated Security=True;");


        public Login_Form()
        {
            InitializeComponent();
        }

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Welcomeform wc = new Welcomeform();
            wc.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtpsw.PasswordChar = cbshowpass.Checked ? '\0' : '*';
        }

        private void lbrg_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Colonist_Register cr = new Colonist_Register();
            cr.Show();
            this.Hide();
        }

        private void loaddata()
        {
            un = txtun.Text;
            pw= txtpsw.Text;
            role = cbRole.Text;
        }
        private void btnlogin_Click(object sender, EventArgs e)
        {
            try
    {
             loaddata();

        if (string.IsNullOrWhiteSpace(un) || string.IsNullOrWhiteSpace(pw) || string.IsNullOrWhiteSpace(role))
        {
            MessageBox.Show("Please enter username, password, and select a role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        //  select role
        string tableName = "";
        switch (role)
        {
            case "Colonist":
                tableName = "Colonist";
                break;
            case "Admin":
                tableName = "SystemAdministrator";
                break;
            case "Pilot":
                tableName = "Astronomer";
                break;
            default:
                MessageBox.Show("Please select a valid role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
        }

            //  check username and password
        string query = $"SELECT COUNT(1) FROM {tableName} WHERE Username = @Username AND Password = @Password";

        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            
            cmd.Parameters.AddWithValue("@Username", un);
            cmd.Parameters.AddWithValue("@Password", pw);

            // Open connection 
            conn.Open();
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();

            if (count == 1)
            {
                MessageBox.Show($"Welcome, {role}!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
               
                switch (role)
                {
                    case "Colonist":
                        Colonist_Dashbord colonistForm = new Colonist_Dashbord();
                        colonistForm.Show();
                        break;
                    case "Admin":
                        Colonoist_Admin_view cav = new Colonoist_Admin_view();
                                cav.Show();

                        
                        break;
                    case "Pilot":
                        pilot_dashboard pilotForm = new pilot_dashboard();
                        pilotForm.Show();
                        break;
                    
                }
                this.Hide(); 
            }
            else
            {
               
                MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        }
    }
}
