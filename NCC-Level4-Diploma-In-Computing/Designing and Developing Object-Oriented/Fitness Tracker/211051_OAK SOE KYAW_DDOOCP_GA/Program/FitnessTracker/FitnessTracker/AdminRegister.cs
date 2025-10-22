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
    public partial class AdminRegister : Form
    {
        FitnessDataSetTableAdapters.AdministratorTableAdapter Admin = new FitnessDataSetTableAdapters.AdministratorTableAdapter();
        DataTable Admindta = new DataTable();

        private bool isPasswordVisible = false;

        public AdminRegister()
        {
            InitializeComponent();
        }

        public void AdminAutoID()
        {
            Admindta = Admin.GetData();

            if (Admindta.Rows.Count == 0)
            {
                txtAdminID.Text = "A001";
            }
            else
            {
                int size = Admindta.Rows.Count - 1;
                string oldid = Admindta.Rows[size][0].ToString();
                int newid = Convert.ToInt32(oldid.Substring(1, 3));

                if (newid >= 1 && newid < 9)
                {
                    txtAdminID.Text = "A00" + (newid + 1);
                }
                else if (newid >= 9 && newid < 99)
                {
                    txtAdminID.Text = "A0" + (newid + 1);
                }
                else if (newid >= 99 && newid < 999)
                {
                    txtAdminID.Text = "A" + (newid + 1);
                }
            }
        }

        private void Clear()
        {
            txtAdminName.Clear();
            txtAdminPassword.Clear();
            txtAdminPhone.Clear();
            txtAdminAddress.Clear();
            txtAdminEmail.Clear();
            txtAdminName.Focus();
        }

        private void AdminRegister_Load(object sender, EventArgs e)
        {
            AdminAutoID();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            String password = txtAdminPassword.Text;
            String AdminName = txtAdminName.Text;

            try
            {

                if (txtAdminName.Text == "")
                {
                    MessageBox.Show("Please Fill Admin Name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminName.Focus();
                }
                else if (txtAdminPassword.Text == "")
                {
                    MessageBox.Show("Please Fill Admin Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminPassword.Focus();
                }
                else if (txtAdminPhone.Text == "")
                {
                    MessageBox.Show("Please Fill Admin Phone Number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminPhone.Focus();
                }
                else if (txtAdminAddress.Text == "")
                {
                    MessageBox.Show("Please Fill Admin Address!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (txtAdminEmail.Text == "")
                {
                    MessageBox.Show("Please Fill Admin Email!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminEmail.Focus();
                }                
                else if (password.Length < 12 || password.Length > 16)
                {
                    MessageBox.Show("Please enter Vaild Password Length, it should be between 12 and 16", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminPassword.Focus();
                }
                else if (!password.Any(char.IsUpper))
                {
                    MessageBox.Show("Please include Upper Character", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminPassword.Focus();
                }

                else if (!password.Any(char.IsLower))
                {
                    MessageBox.Show("Please include lower Character", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminPassword.Focus();
                }
                else if (!password.Any(char.IsDigit))
                {
                    MessageBox.Show("Please include number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminPassword.Focus();
                }
                else if (!AdminName.Any(char.IsDigit))
                {
                    MessageBox.Show("Please include number in Admin Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAdminName.Focus();
                }
                else
                {
                    clsAdmin Admins = new clsAdmin();
                    Admins.AID = txtAdminID.Text;
                    Admins.AName = txtAdminName.Text;
                    Admins.APassword = txtAdminPassword.Text;
                    Admins.APhone = txtAdminPhone.Text;
                    Admins.AAddress = txtAdminAddress.Text;
                    Admins.AEmail = txtAdminEmail.Text;

                    int insertquery = Admin.AdministratorRegister(Admins.AID, Admins.AName, Admins.APassword, Admins.APhone, Admins.AAddress, Admins.AEmail);

                    if (insertquery > 0)
                    {
                        MessageBox.Show("Admin data inserted save Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        AdminAutoID();

                        AdminLogin Alogin = new AdminLogin();
                        this.Hide();
                        Alogin.ShowDialog();
                    }
                }
            }
            catch(Exception error)
            {
                MessageBox.Show("Please Try Again!", error.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtAdminPassword.UseSystemPasswordChar = !isPasswordVisible;
            btnpass.Text = isPasswordVisible ? "Hide" : "Show";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }
    }
}
