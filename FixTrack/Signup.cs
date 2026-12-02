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
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        private void Signup_Load(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void lblFullName_Click(object sender, EventArgs e)
        {

        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }


        private void btnSignup_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Full Name Validation
            if (!ValidationHelper.IsValidName(fullName))
            {
                MessageBox.Show("Please enter a valid full name.",
                    "Invalid Name",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtFullName.Focus();
                return;
            }

            // Email Validation
            if (!ValidationHelper.IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Clear();
                txtEmail.Focus();
                return;
            }

            // Username Validation
            if (!ValidationHelper.IsValidUsername(username))
            {
                MessageBox.Show(
                    "Username must contain 4-50 letters, numbers or underscores.",
                    "Invalid Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsername.Clear();
                txtUsername.Focus();
                return;
            }

            // Password Validation
            if (!ValidationHelper.IsValidPassword(password))
            {
                MessageBox.Show(
                    "Password must contain 8-128 characters, " +
                    "an uppercase letter, a lowercase letter, " +
                    "a number and a special character. No spaces.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Clear();
                txtConfirmPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Confirm Password Validation
            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            // Database Registration
            try
            {
                using (FixTrackDataDataContext db =
                    new FixTrackDataDataContext())
                {
                    bool exists = db.Users.Any(
                        u => u.Username == username);

                    if (exists)
                    {
                        MessageBox.Show(
                            "Username already exists.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtUsername.Clear();
                        txtUsername.Focus();
                        return;
                    }

                    User newUser = new User
                    {
                        FullName = fullName,
                        Email = email,
                        Username = username,
                        PasswordHash =
                            PasswordHelper.HashPassword(password),
                        CreatedAt = DateTime.Now
                    };

                    db.Users.InsertOnSubmit(newUser);
                    db.SubmitChanges();

                    MessageBox.Show(
                        "Account created successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message);
            }
        }


        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
       !chkShowPassword.Checked;

            txtConfirmPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

            if (!ValidationHelper.IsValidEmail(txtEmail.Text.Trim()))
            {
                errorProvider1.SetError(
                    txtEmail, "Enter a valid email. Example: name@gmail.com");

                txtEmail.BackColor = Color.MistyRose;
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
                txtEmail.BackColor = Color.Honeydew;
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

            if (!ValidationHelper.IsValidUsername(txtUsername.Text.Trim()))
            {
                errorProvider1.SetError(
                    txtUsername, "Use 4-50 letters, numbers or underscores.");

                txtUsername.BackColor = Color.MistyRose;
            }
            else
            {
                errorProvider1.SetError(txtUsername, "");
                txtUsername.BackColor = Color.Honeydew;
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (!ValidationHelper.IsValidPassword(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword,
                    "Use 8-128 characters, uppercase, lowercase, number and special character. No spaces.");

                txtPassword.BackColor = Color.MistyRose;
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
                txtPassword.BackColor = Color.Honeydew;
            }

            ValidateConfirmPassword();
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            ValidateConfirmPassword();
        }


        private void ValidateConfirmPassword()
        {
            if (txtConfirmPassword.Text == "")
            {
                errorProvider1.SetError(txtConfirmPassword, "");
                txtConfirmPassword.BackColor = Color.White;
            }
            else if (txtPassword.Text != txtConfirmPassword.Text)
            {
                errorProvider1.SetError(txtConfirmPassword,
                    "Passwords do not match.");

                txtConfirmPassword.BackColor = Color.MistyRose;
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
                txtConfirmPassword.BackColor = Color.Honeydew;
            }
        }

    }
}
