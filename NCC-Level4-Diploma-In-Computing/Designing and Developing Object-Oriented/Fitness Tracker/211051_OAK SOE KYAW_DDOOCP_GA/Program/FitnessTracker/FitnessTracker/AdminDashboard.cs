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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            txtAdminLoginID.Text = AdminLogin.LoginAdminUserID;
            txtAdminLoginName.Text = AdminLogin.LoginAdminUserName;
        }

        private void activitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Activities act = new Activities();
            this.Hide();
            act.ShowDialog();

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminStart AST = new AdminStart();
            this.Hide();
            AST.ShowDialog();
        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User user = new User();
            this.Hide();
            user.ShowDialog();
        }
    }
}
