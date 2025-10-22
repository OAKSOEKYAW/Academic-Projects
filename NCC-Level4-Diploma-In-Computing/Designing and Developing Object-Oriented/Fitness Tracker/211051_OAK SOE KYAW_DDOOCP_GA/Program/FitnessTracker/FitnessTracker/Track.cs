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
    public partial class Track : Form
    {
        FitnessDataSetTableAdapters.TrackTBTableAdapter track = new FitnessDataSetTableAdapters.TrackTBTableAdapter();
        DataTable Trackdta = new DataTable();

        public Track()
        {
            InitializeComponent();
        }

        private void Track_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fitnessDataSet.TrackTB' table. You can move, or remove it, as needed.
            this.trackTBTableAdapter.Fill(this.fitnessDataSet.TrackTB);

            Trackdta = track.GetData();
            dgvTrack.DataSource = Trackdta;

            Trackdta = track.GetDataByUserID(UserLogin.LoginUserID);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int CBurn = Convert.ToInt32(txtCBurn.Text);
                int Weigh = Convert.ToInt32(txtBodyWeigh.Text);
                int Time = Convert.ToInt32(txtTime.Text);
                int Result = (CBurn * Weigh * Time);

                txtTotalCalorie.Text = Convert.ToString(Result);
            }
            catch (Exception error)
            {
                MessageBox.Show("Something went wrong", error.Message);
            }
        }

        public void Clearall()
        {
            txtCBurn.Clear();
            txtTotalCalorie.Clear();
            txtTime.Clear();
            txtBodyWeigh.Clear();
        }

        private void dgvTrack_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int Row = dgvTrack.CurrentRow.Index;
            txtTrackID.Text = dgvTrack[0, Row].Value.ToString();
            txtPrimaryGoal.Text = dgvTrack[4, Row].Value.ToString();

            dgvTrack.Refresh();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int Goal = Convert.ToInt32(txtPrimaryGoal.Text);
            if (Convert.ToInt32(txtTotalCalorie.Text) >= Goal)
            {
                track.UpdateTrack("Complete", Convert.ToInt32(txtTotalCalorie.Text), txtTrackID.Text);
                MessageBox.Show("Your Goal is Success");

                dgvTrack.DataSource = track.GetDataByUserID(UserLogin.LoginUserID);
                dgvTrack.Refresh();
                Clearall();
            }
            else
            {
                MessageBox.Show("Your Goal is not Success");

                UserLogin User = new UserLogin();
                this.Hide();
                User.ShowDialog();
            }
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User user = new User();
            this.Hide();
            user.ShowDialog();
        }

        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserSearch Search = new UserSearch();
            this.Hide();
            Search.ShowDialog();
        }

        private void goalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Goal goal = new Goal();
            this.Hide();
            goal.ShowDialog();
        }
    }
}
