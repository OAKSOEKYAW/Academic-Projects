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
    public partial class UserLogin : Form
    {
        FitnessDataSetTableAdapters.AppUserTBTableAdapter User = new FitnessDataSetTableAdapters.AppUserTBTableAdapter();
        DataTable Userdta = new DataTable();

        private bool isPasswordVisible = false;

        int logincount = 0;
        public static String LoginUserName;
        public static String LoginUserID;

        public UserLogin()
        {
            InitializeComponent();
        }

        private void UserLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (logincount == 2)
            {
                MessageBox.Show("Wrong User Name or Password, Login Attempt 3");
                Application.Exit();
            }
            else
            {
                if (txtUserName.Text == "")
                {
                    MessageBox.Show("Please Fill User Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUserName.Focus();
                }
                else if (txtUserPassword.Text == "")
                {
                    MessageBox.Show("Plase Fill Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUserPassword.Focus();
                }
                else
                {
                    clsUser UserOBJ = new clsUser();
                    UserOBJ.UName = txtUserName.Text;
                    UserOBJ.UPassword = txtUserPassword.Text;

                    Userdta = User.AppUserLogin(UserOBJ.UName, UserOBJ.UPassword);
                    if (Userdta.Rows.Count > 0)
                    {
                        MessageBox.Show("Login Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoginUserID = Userdta.Rows[0][0].ToString();
                        LoginUserName = Userdta.Rows[0][1].ToString();

                        UserDashboard Dashboard = new UserDashboard();
                        this.Hide();
                        Dashboard.ShowDialog();
                    }
                    else
                    {
                        logincount += 1;
                        MessageBox.Show("Wrong User Name or Password, Login Attempt " + logincount);
                    }
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnshowpass_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtUserPassword.UseSystemPasswordChar = !isPasswordVisible;
            btnshowpass.Text = isPasswordVisible ? "Hide" : "Show";
        }
    }
}
