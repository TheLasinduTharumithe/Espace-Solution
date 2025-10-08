using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Espace_Solution
{
    public partial class Adminsdashboard : Form
    {
        public Adminsdashboard()
        {
            InitializeComponent();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Trip_Register tr    = new Trip_Register();
            tr.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            E_jet_Register ejr = new E_jet_Register();
            ejr.Show();
            this.Hide();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Job_Register job = new Job_Register();
            job.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Report_Register report = new Report_Register();
            report.Show();
            this.Hide();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Dependent_Register dependent = new Dependent_Register();
            dependent.Show();
            this.Hide();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
           Colonoist_Admin_view colonoist_Admin_View = new Colonoist_Admin_view();
            colonoist_Admin_View.Show();
            this.Hide();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            House_Register house = new House_Register();
            house.Show();
            this.Hide();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            Pilot_Register pr   = new Pilot_Register();
            pr.Show();
            this.Hide();
        }

        private void pbclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            login.Show();
            this.Hide();
        }
    }
}
