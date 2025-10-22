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
    public partial class Goal : Form
    {
        FitnessDataSetTableAdapters.TrackTBTableAdapter Track = new FitnessDataSetTableAdapters.TrackTBTableAdapter();
        FitnessDataSetTableAdapters.AppUserTBTableAdapter User = new FitnessDataSetTableAdapters.AppUserTBTableAdapter();
        FitnessDataSetTableAdapters.FitnessActivityTBTableAdapter Activity = new FitnessDataSetTableAdapters.FitnessActivityTBTableAdapter();

        DataTable Trackdta = new DataTable();
        DataTable Userdta = new DataTable();
        DataTable Activitydta = new DataTable();

        public Goal()
        {
            InitializeComponent();
        }

        public void TrackAutoID()
        {
            Trackdta = Track.GetData();

            if (Trackdta.Rows.Count == 0)
            {
                txtTrackID.Text = "T001";
            }
            else
            {
                int size = Trackdta.Rows.Count - 1;
                string oldid = Trackdta.Rows[size][0].ToString();
                int newid = Convert.ToInt32(oldid.Substring(1, 3));

                if (newid >= 1 && newid < 9)
                {
                    txtTrackID.Text = "T00" + (newid + 1);
                }
                else if (newid >= 9 && newid < 99)
                {
                    txtTrackID.Text = "T" + (newid + 1);
                }
                else if (newid >= 99 && newid < 999)
                {
                    txtTrackID.Text = "T" + (newid + 1);
                }
            }
        } 

        private void Goal_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fitnessDataSet.FitnessActivityTB' table. You can move, or remove it, as needed.
            this.fitnessActivityTBTableAdapter.Fill(this.fitnessDataSet.FitnessActivityTB);
            txtUserID.Text = UserLogin.LoginUserID;
            txtUserName.Text = UserLogin.LoginUserName;
            TrackAutoID();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            String ID = comboBox1.SelectedValue.ToString();
            txtActivityID.Text = ID;
            Activitydta = Activity.SelectedActivity(txtActivityID.Text);

            if (Activitydta.Rows.Count > 0)
            {
                txtMOne.Text = Activitydta.Rows[0]["MetricOne"].ToString();
                txtMTwo.Text = Activitydta.Rows[0]["MetricTwo"].ToString();
                txtMThree.Text = Activitydta.Rows[0]["MetricThree"].ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtGoal.Text == "")
                {
                    MessageBox.Show("Please Enter Your Goal");
                }
                int recordcount = Track.InsertTrack(txtTrackID.Text, txtUserID.Text, txtActivityID.Text, comboBox1.Text, Convert.ToInt32(txtGoal.Text), "Incomplete", dgpGoalDate.Value.ToString());

                if (recordcount > 0)
                {
                    MessageBox.Show("Goal Added Successfully");

                    Track T = new Track();
                    this.Hide();
                    T.ShowDialog();
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Something went wrong", error.Message);
            }
        }

        private void registerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User user = new User();
            this.Hide();
            user.ShowDialog();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserDashboard Dash = new UserDashboard();
            this.Hide();
            Dash.ShowDialog();
        }

        private void trackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Track track = new Track();
            this.Hide();
            track.ShowDialog();
        }
    }
}
