using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FixTrack
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (!ValidationHelper.IsValidUsername(username))
            {
                MessageBox.Show("Please enter a valid username.",
                    "Invalid Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                ClearLoginFields();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your password.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            try
            {
                using (FixTrackDataDataContext db =
                    new FixTrackDataDataContext())
                {
                    var user = db.Users.FirstOrDefault(
                        u => u.Username == username);

                    if (user != null &&
                        PasswordHelper.VerifyPassword(
                            password, user.PasswordHash))
                    {
                        this.Hide();


                        using (Dashboard dashboard = new Dashboard(
                            user.UserID,
                            user.FullName,
                            user.Username))
                        {
                            dashboard.ShowDialog();
                        }

                        ClearLoginFields();
                        this.Show();

                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid username or password.",
                            "Login Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        ClearLoginFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);
            }
        }

        private void ClearLoginFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();

            chkShowPassword.Checked = false;

            txtUsername.Focus();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lnkSignup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (Signup signup = new Signup())
            {
                signup.ShowDialog(this);
            }
        }
    }
}
