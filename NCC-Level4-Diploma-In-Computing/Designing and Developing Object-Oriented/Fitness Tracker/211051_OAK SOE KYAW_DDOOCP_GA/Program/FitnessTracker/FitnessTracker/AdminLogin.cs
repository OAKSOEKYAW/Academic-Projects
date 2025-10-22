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
    public partial class AdminLogin : Form
    {
        FitnessDataSetTableAdapters.AdministratorTableAdapter Admin = new FitnessDataSetTableAdapters.AdministratorTableAdapter();
        DataTable Admindta = new DataTable();

        private bool isPasswordVisible = false;

        int logincount = 0;
        public static String LoginAdminUserName;
        public static String LoginAdminUserID;

        public AdminLogin()
        {
            InitializeComponent();
        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try{
            if (logincount == 2)
            {
                MessageBox.Show("Wrong User Name or Password, Login Attempt 3");
                Application.Exit();
            }
            else
            {
                if(txtAdminUserName.Text == "")
                {
                    MessageBox.Show("Please Fill User Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminUserName.Focus();
                }
                else if (txtAdminPassword.Text == "")
                {
                    MessageBox.Show("Plase Fill Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminPassword.Focus();
                }
                else
                {
                    clsAdmin AdminOBJ = new clsAdmin();
                    AdminOBJ.AName = txtAdminUserName.Text;
                    AdminOBJ.APassword = txtAdminPassword.Text;
                    Admindta = Admin.AdminLogin(AdminOBJ.AName, AdminOBJ.APassword);

                if (Admindta.Rows.Count > 0)
                {
                    MessageBox.Show("Login Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoginAdminUserID = Admindta.Rows[0][0].ToString();
                    LoginAdminUserName = Admindta.Rows[0][1].ToString();

                    AdminDashboard AdminDash = new AdminDashboard();
                    this.Hide();
                    AdminDash.ShowDialog();
                }
                else
                {
                    logincount += 1;
                    MessageBox.Show("Wrong User Name or Password, Login Attempt" + logincount);
                }
                }                
            }
            }
            catch(Exception error)
            {
                MessageBox.Show("Please Try Again!", error.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnpass_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtAdminPassword.UseSystemPasswordChar = !isPasswordVisible;
            btnpass.Text = isPasswordVisible ? "Hide" : "Show";
        }
    }
}
