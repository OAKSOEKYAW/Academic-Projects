using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace FitnessTracker
{
    public partial class UserRegister : Form
    {
        FitnessDataSetTableAdapters.AppUserTBTableAdapter User = new FitnessDataSetTableAdapters.AppUserTBTableAdapter();
        DataTable Userdta = new DataTable();

        private bool isPasswordVisible = false;

        public UserRegister()
        {
            InitializeComponent();
        }
        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User User = new User();
            this.Hide();
            User.ShowDialog();
        }
        public void UserAutoID()
        {
            Userdta = User.GetData();

            if (Userdta.Rows.Count == 0)
            {
                lblUID.Text = "U001";
            }
            else
            {
                int size = Userdta.Rows.Count - 1;
                string oldid = Userdta.Rows[size][0].ToString();
                int newid = Convert.ToInt32(oldid.Substring(1, 3));

                if (newid >= 1 && newid < 9)
                {
                    lblUID.Text = "U00" + (newid + 1);
                }
                else if (newid >= 9 && newid < 99)
                {
                    lblUID.Text = "U0" + (newid + 1);
                }
                else if (newid >= 99 && newid < 999)
                {
                    lblUID.Text = "U" + (newid + 1);
                }
            }
        }

        public void Clear()
        {
            txtUserName.Text = "";
            txtUserPassword.Text = "";
            txtUserPhone.Text = "";
            txtUserEmail.Text = "";
        }

        private void UserRegister_Load(object sender, EventArgs e)
        {
            UserAutoID();
        }

        private bool is_ValidPassword(String Password)
        {
            bool is_Valid = true;
            Regex has_Number = new Regex(@"[0-9]");
            Regex has_UpperCharacter = new Regex(@"[A-Z]");
            Regex has_LowerCharacter = new Regex(@"[a-z]");
            Regex has_MinMaxCharacter = new Regex(@".{12,}");

            if (!has_Number.IsMatch(Password))
            {
                lblDigit.Text = "Include at least 1 Digit (0-9)";
                lblDigit.ForeColor = Color.Red;
                txtUserPassword.Focus();
                is_Valid = false;
            }
            else
            {
                lblDigit.Text = "At least 1 digit is included";
                lblDigit.ForeColor = Color.Green;
            }
            if (!has_UpperCharacter.IsMatch(Password))
            {
                lblCap.Text = "Include At least 1 Upper Character";
                lblCap.ForeColor = Color.Red;
                txtUserPassword.Focus();
                is_Valid = false;
            }
            else
            {
                lblCap.Text = "At least 1 Upper Character is included";
                lblCap.ForeColor = Color.Green;
            }

            if (!has_LowerCharacter.IsMatch(Password))
            {
                lblSmall.Text = "Include At least 1 Small Character";
                lblSmall.ForeColor = Color.Red;
                txtUserPassword.Focus();
                is_Valid = false;
            }
            else
            {
                lblSmall.Text = "At least 1 Small Character is included";
                lblSmall.ForeColor = Color.Green;
            }

            if (!has_MinMaxCharacter.IsMatch(Password))
            {
                lblLength.Text = "Length must be at least 12 Character";
                lblLength.ForeColor = Color.Red;
                txtUserPassword.Focus();
                is_Valid = false;
            }
            else
            {
                lblLength.Text = "Sufficient password Length";
                lblLength.ForeColor = Color.Green;
            }
            return is_Valid;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                String password = txtUserPassword.Text;
                String UserName = txtUserName.Text;

            if (txtUserName.Text == "")
            {
                MessageBox.Show("Please Fill User Name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Focus();
            }
            else if (txtUserPassword.Text == "")
            {
                MessageBox.Show("Please Fill User Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserPassword.Focus();
            }
            else if (txtUserPhone.Text == "")
            {
                MessageBox.Show("Please Fill User Phone Number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserPhone.Focus();
            }
            else if (txtUserEmail.Text == "")
            {
                MessageBox.Show("Please Fill User Email!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserEmail.Focus();
            }
            else if (password.Length < 12 || password.Length > 16)
            {
                MessageBox.Show("Please Fill Valid Password Length, it should be between 12 and 16", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserPassword.Focus();
            }
            else if (!password.Any(char.IsUpper))
            {
                MessageBox.Show("Please include Upper Character", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserPassword.Focus();
            }
            else if (!password.Any(char.IsLower))
            {
                MessageBox.Show("Please include lower Character", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserPassword.Focus();
            }
            else if (!password.Any(char.IsDigit))
            {
                MessageBox.Show("Please include number in password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserPassword.Focus();
            }
            else if (!UserName.Any(char.IsDigit))
            {
                MessageBox.Show("Please include number in User Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Focus();
            }
            else
            {
                clsUserRegsiter Users = new clsUserRegsiter();
                Users.UID = lblUID.Text;
                Users.UName = txtUserName.Text;
                Users.UPassword = txtUserPassword.Text;
                Users.UPhone = txtUserPhone.Text;
                Users.UEmail = txtUserEmail.Text;
                int insertquery = User.AppUserRegister(Users.UID, Users.UName, Users.UPassword, Users.UPhone, Users.UEmail);


                if (insertquery > 0)
                {
                    MessageBox.Show("User data insert Successfully Save", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Clear();
                    UserAutoID();

                    UserLogin Ulogin = new UserLogin();
                    this.Hide();
                    Ulogin.ShowDialog();
                }

            }
            }
            catch (Exception error)
            {
                MessageBox.Show("Please Try Again!", error.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtUserPassword_TextChanged(object sender, EventArgs e)
        {
            bool VPassword = is_ValidPassword(txtUserPassword.Text);
            lblCap.Visible = true;
            lblLength.Visible = true;
            lblSmall.Visible = true;
            lblDigit.Visible = true;
        }

        private void btnpass_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtUserPassword.UseSystemPasswordChar = !isPasswordVisible;
            btnpass.Text = isPasswordVisible ? "Hide" : "Show";
        }
    }
}
