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
    public partial class UserDashboard : Form
    {
        public UserDashboard()
        {
            InitializeComponent();
        }

        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserSearch search = new UserSearch();
            this.Hide();
            search.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User user = new User();
            this.Hide();
            user.ShowDialog();
        }

        private void goalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Goal goal = new Goal();
            this.Hide();
            goal.ShowDialog();
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {

        }

        private void trackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Track track = new Track();
            this.Hide();
            track.ShowDialog();
        }
    }
}
