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
    public partial class Activities : Form
    {
        FitnessDataSetTableAdapters.FitnessActivityTBTableAdapter Activity = new FitnessDataSetTableAdapters.FitnessActivityTBTableAdapter();
        DataTable ActivityDta = new DataTable();


        public Activities()
        {
            InitializeComponent();
        }

        public void ActivityAutoID() 
        { 
            ActivityDta = Activity.GetData(); 

            if (ActivityDta.Rows.Count == 0) 
            { 
                txtFitnessActivityID.Text = "a001"; 
            } 
            else 
            { 
                int size = ActivityDta.Rows.Count - 1; 
                string oldid = ActivityDta.Rows[size][0].ToString(); 
                int newid = Convert.ToInt32(oldid.Substring(1, 3)); 

                if(newid>=1 && newid<9) 
                { 
                    txtFitnessActivityID.Text = "a00" + (newid + 1); 
                } 
                else if (newid >= 9 && newid < 99) 
                { 
                    txtFitnessActivityID.Text = "a0" + (newid + 1); 
                } 
                else if(newid >= 99 && newid < 999) 
                { 
                    txtFitnessActivityID.Text = "a" + (newid + 1); 
                } 
            } 
        } 

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtFitnessActivityName.Text == "")
                {
                    MessageBox.Show("Please Fill Fitness Activity Name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtFitnessActivityName.Focus();
                }
                else if (txtM1.Text == "")
                {
                    MessageBox.Show("Please Fill Metric One!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtM1.Focus();
                }
                else if (txtM2.Text == "")
                {
                    MessageBox.Show("Please Fill Metric Two!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtM2.Focus();
                }
                else if (txtM3.Text == "")
                {
                    MessageBox.Show("Please Fill Metric Three!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtM3.Focus();
                }

                else
                {
                    clsActivity Activities = new clsActivity();
                    Activities.AID = txtFitnessActivityID.Text;
                    Activities.AName = txtFitnessActivityName.Text;
                    Activities.M1 = txtM1.Text;
                    Activities.M2 = txtM2.Text;
                    Activities.M3 = txtM3.Text;

                    Activity.FitnessActivityUpdate(Activities.AName, Activities.M1, Activities.M2, Activities.M3, Activities.AID);
                    MessageBox.Show("Fitness Activity Successfully Updated");

                    dgvActivity.DataSource = Activity.GetData();
                    dgvActivity.Refresh();

                    Clearall();
                    ActivityAutoID();
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Something went wrong",error.Message);
            }
        }
                public void Clearall()
                {
                    txtFitnessActivityName.Text = "";
                    txtM1.Text = "";
                    txtM2.Text = "";
                    txtM3.Text = "";               
                }

        private void activitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void Activities_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fitnessDataSet.FitnessActivityTB' table. You can move, or remove it, as needed.
            this.fitnessActivityTBTableAdapter.Fill(this.fitnessDataSet.FitnessActivityTB);

            ActivityAutoID();
        
        }

        private void dgvActivity_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int row = dgvActivity.CurrentRow.Index;
            txtFitnessActivityID.Text = dgvActivity[0,row].Value.ToString();
            txtFitnessActivityName.Text = dgvActivity[1,row].Value.ToString();
            txtM1.Text = dgvActivity[2,row].Value.ToString();
            txtM2.Text = dgvActivity[3,row].Value.ToString();
            txtM3.Text = dgvActivity[4,row].Value.ToString();
        }

        private void btnInsertActivity_Click(object sender, EventArgs e)
        {
            if (txtFitnessActivityName.Text == "")
            {
                MessageBox.Show("Please Fill Fitness Activity Name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFitnessActivityName.Focus();
            }
            else if (txtM1.Text == "")
            {
                MessageBox.Show("Please Fill Metric One!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtM1.Focus();
            }
            else if (txtM2.Text == "")
            {
                MessageBox.Show("Please Fill Metric Two!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtM2.Focus();
            }
            else if (txtM3.Text == "")
            {
                MessageBox.Show("Please Fill Metric Three!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtM3.Focus();
            }
            else
            {
                clsActivity Activities = new clsActivity();
                Activities.AID = txtFitnessActivityID.Text;
                Activities.AName = txtFitnessActivityName.Text;
                Activities.M1 = txtM1.Text;
                Activities.M2 = txtM2.Text;
                Activities.M3 = txtM3.Text;

                int insertquery = Activity.InsertFitnessActivity(Activities.AID, Activities.AName, Activities.M1, Activities.M2, Activities.M3);

                if (insertquery > 0)
                {
                    MessageBox.Show("Admin data insert Successfully Save", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    dgvActivity.DataSource = Activity.GetData();
                    dgvActivity.Refresh();

                    Clearall();
                    ActivityAutoID();
                }
              } 
            }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int DelRow = dgvActivity.CurrentCell.RowIndex;
            dgvActivity.Rows.RemoveAt(DelRow);

            Activity.DeleteFitnessActivity(txtFitnessActivityID.Text);
            MessageBox.Show("Activity Deleted Successfully");

            Clearall();
            ActivityAutoID();
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminDashboard ADB = new AdminDashboard();
            this.Hide();
            ADB.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminStart AST = new AdminStart();
            this.Hide();
            AST.ShowDialog();
        }

        private void goToUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User user = new User();
            this.Hide();
            user.ShowDialog();
        } 
      }
   }

