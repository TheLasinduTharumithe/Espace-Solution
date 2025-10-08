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
    public partial class Welcomeform : Form
    {
        public Welcomeform()
        {
            InitializeComponent();
        }

        private void Welcomeform_Load(object sender, EventArgs e)
        {
            pbclose.Parent = pictureBox1;
            pbclose.BackColor= Color.Transparent;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btngs_Click(object sender, EventArgs e)
        {
         Login_Form lf = new Login_Form();
            lf.Show();
            this.Hide();
        }
    }
}
