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
    public partial class UserSearch : Form
    {
        FitnessDataSetTableAdapters.TrackTBTableAdapter track = new FitnessDataSetTableAdapters.TrackTBTableAdapter();
        DataTable trackdta = new DataTable();

        public UserSearch()
        {
            InitializeComponent();
        }

        private void UserSearch_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fitnessDataSet.TrackTB' table. You can move, or remove it, as needed.
            this.trackTBTableAdapter.Fill(this.fitnessDataSet.TrackTB);

            dgvSearch.DataSource = track.GetDataByUserID(UserLogin.LoginUserID);
            dgvSearch.Refresh();


        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                dgvSearch.DataSource = track.SearchByActivityName(UserLogin.LoginUserID, txtSearchTrack.Text);
            }
            catch (Exception error)
            {
                MessageBox.Show("Something went wrong", error.Message);
            }
        }

        private void accountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User user = new User();
            this.Hide();
            user.ShowDialog();
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserDashboard Dash = new UserDashboard();
            this.Hide();
            Dash.ShowDialog();
        }
    }
}
