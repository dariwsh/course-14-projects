using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02_Login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txPassword_TextChanged(object sender, EventArgs e)
        {
        
        }

        private void txPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Space)
            {
                e.Handled = true;
                return;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {


            string username = txname.Text.Trim();
            if(String.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please Enter username ", "username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txPassword.Focus();
                return;
            }



            string password = txPassword.Text.Trim();
            if(string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please Enter Password ", "Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txPassword.Focus();
                return;
            }

            if(password.Length < 6)
            {
                MessageBox.Show("Please Enter Password 6 length ", "Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txPassword.Focus();
                return;
            }


            MessageBox.Show("Success ", "Titel" , MessageBoxButtons.OK , MessageBoxIcon.Exclamation);
        }

        private void txname_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Space)
            {
                e.Handled = true;
                return;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are your shore Exit ?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
