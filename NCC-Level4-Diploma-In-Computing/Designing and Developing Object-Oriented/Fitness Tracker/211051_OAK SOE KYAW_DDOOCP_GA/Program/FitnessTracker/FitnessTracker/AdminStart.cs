using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FitnessTracker
{
    public partial class AdminStart : Form
    {
        public AdminStart()
        {
            InitializeComponent();
        }

        private void btnCurrentAdmin_Click(object sender, EventArgs e)
        {
            AdminLogin ALogin = new AdminLogin();
            this.Hide();
            ALogin.ShowDialog();
        }

        private void btnNewAdmin_Click(object sender, EventArgs e)
        {
            AdminRegister ARegister = new AdminRegister();
            this.Hide();
            ARegister.ShowDialog();
        }

        private void AdminStart_Load(object sender, EventArgs e)
        {

        }
    }
}
