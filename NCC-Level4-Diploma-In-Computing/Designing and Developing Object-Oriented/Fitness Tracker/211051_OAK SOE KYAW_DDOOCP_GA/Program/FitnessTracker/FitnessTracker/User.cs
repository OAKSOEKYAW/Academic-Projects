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
    public partial class User : Form
    {
        public User()
        {
            InitializeComponent();
        }

        private void registerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserRegister UserRegister = new UserRegister();
            this.Hide();
            UserRegister.ShowDialog();
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserLogin UserLogin = new UserLogin();
            this.Hide();
            UserLogin.ShowDialog();
        }

        private void User_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            UserLogin ul = new UserLogin();
            this.Hide();
            ul.ShowDialog();
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            UserRegister ur = new UserRegister();
            this.Hide();
            ur.ShowDialog();
        }
    }
}
