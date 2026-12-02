
using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FixTrack
{
    public partial class AddCustomer : Form
    {
        // ========================================
        // 01. VARIABLES
        // ========================================

        private int currentUserID;
        private int currentCustomerID;
        private bool isEditMode = false;


        // ========================================
        // 02. CONSTRUCTORS
        // ========================================

        // Default Constructor

        public AddCustomer()
        {
            InitializeComponent();

            SetPlaceholder(txtFullName,
                "Enter customer's full name");

            SetPlaceholder(txtPhone,
                "Example: 0771234567");

            SetPlaceholder(txtEmail,
                "Example: name@gmail.com");
        }


        // Add Customer Constructor

        public AddCustomer(int userID) : this()
        {
            currentUserID = userID;
        }


        // Edit Customer Constructor

        public AddCustomer(int userID, int customerID)
            : this(userID)
        {
            currentCustomerID = customerID;
            isEditMode = true;

            this.Text = "FixTrack - Edit Customer";

            lblHeading.Text = "Edit Customer";

            lblDescription.Text =
                "Update customer information.";

            btnSave.Text = "UPDATE CUSTOMER";

            LoadCustomerDetails();
        }


        // ========================================
        // 03. FORM LOAD EVENT
        // ========================================

        private void AddCustomer_Load(
            object sender, EventArgs e)
        {

        }


        // ========================================
        // 04. PLACEHOLDER TEXT
        // ========================================

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            IntPtr wParam,
            string lParam);

        private void SetPlaceholder(
            TextBox textBox, string text)
        {
            SendMessage(textBox.Handle, 0x1501,
                IntPtr.Zero, text);
        }


        // ========================================
        // 05. LOAD EXISTING CUSTOMER
        // ========================================

        private void LoadCustomerDetails()
        {
            try
            {
                using (FixTrackDataDataContext db =
                    new FixTrackDataDataContext())
                {
                    var customer = db.Customers
                        .FirstOrDefault(c =>
                            c.CustomerID == currentCustomerID &&
                            c.UserID == currentUserID);

                    if (customer != null)
                    {
                        txtFullName.Text = customer.FullName;
                        txtPhone.Text = customer.Phone;
                        txtEmail.Text = customer.Email ?? "";
                        txtAddress.Text = customer.Address ?? "";
                    }
                    else
                    {
                        btnSave.Enabled = false;

                        MessageBox.Show(
                            "Customer not found.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                btnSave.Enabled = false;

                MessageBox.Show(
                    "Failed to load customer: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // ========================================
        // 06. FULL NAME LIVE VALIDATION
        // ========================================

        private void txtFullName_TextChanged(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorProvider1.SetError(txtFullName, "");
                txtFullName.BackColor = Color.White;
            }
            else if (!ValidationHelper.IsValidName(
                txtFullName.Text.Trim()))
            {
                errorProvider1.SetError(txtFullName,
                    "Please enter a valid full name.");

                txtFullName.BackColor = Color.MistyRose;
            }
            else
            {
                errorProvider1.SetError(txtFullName, "");

                txtFullName.BackColor = Color.Honeydew;
            }
        }


        // ========================================
        // 07. PHONE LIVE VALIDATION
        // ========================================

        private void txtPhone_TextChanged(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errorProvider1.SetError(txtPhone, "");
                txtPhone.BackColor = Color.White;
            }
            else if (!ValidationHelper.IsValidPhone(
                txtPhone.Text.Trim()))
            {
                errorProvider1.SetError(txtPhone,
                    "Enter a valid phone number. Example: 0771234567");

                txtPhone.BackColor = Color.MistyRose;
            }
            else
            {
                errorProvider1.SetError(txtPhone, "");

                txtPhone.BackColor = Color.Honeydew;
            }
        }


        // ========================================
        // 08. EMAIL LIVE VALIDATION
        // ========================================

        private void txtEmail_TextChanged(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "");

                txtEmail.BackColor = Color.White;
            }
            else if (!ValidationHelper.IsValidEmail(
                txtEmail.Text.Trim()))
            {
                errorProvider1.SetError(txtEmail,
                    "Please enter a valid email address.");

                txtEmail.BackColor = Color.MistyRose;
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");

                txtEmail.BackColor = Color.Honeydew;
            }
        }


        // ========================================
        // 09. SAVE / UPDATE CUSTOMER
        // ========================================

        private void btnSave_Click(
            object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();


            // Full Name Validation

            if (!ValidationHelper.IsValidName(fullName))
            {
                MessageBox.Show(
                    "Please enter a valid full name.",
                    "Invalid Name",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtFullName.Focus();
                return;
            }


            // Phone Number Validation

            if (!ValidationHelper.IsValidPhone(phone))
            {
                MessageBox.Show(
                    "Please enter a valid phone number.",
                    "Invalid Phone Number",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPhone.Focus();
                return;
            }


            // Email Validation

            if (email != "" &&
                !ValidationHelper.IsValidEmail(email))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
                return;
            }


            // Address Validation

            if (address.Length > 255)
            {
                MessageBox.Show(
                    "Address must not exceed 255 characters.",
                    "Invalid Address",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAddress.Focus();
                return;
            }


            // User Validation

            if (currentUserID <= 0)
            {
                MessageBox.Show(
                    "Please login first.");

                return;
            }


            // Database Operations

            try
            {
                using (FixTrackDataDataContext db =
                    new FixTrackDataDataContext())
                {
                    if (isEditMode)
                    {
                        // Update Existing Customer

                        var customer = db.Customers
                            .FirstOrDefault(c =>
                                c.CustomerID == currentCustomerID &&
                                c.UserID == currentUserID);

                        if (customer == null)
                        {
                            MessageBox.Show(
                                "Customer not found.");

                            return;
                        }

                        customer.FullName = fullName;
                        customer.Phone = phone;

                        customer.Email =
                            email == "" ? null : email;

                        customer.Address =
                            address == "" ? null : address;

                        db.SubmitChanges();

                        MessageBox.Show(
                            "Customer updated successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Add New Customer

                        Customer customer = new Customer
                        {
                            UserID = currentUserID,
                            FullName = fullName,
                            Phone = phone,
                            Email = email == "" ? null : email,
                            Address = address == "" ? null : address,
                            CreatedAt = DateTime.Now
                        };

                        db.Customers.InsertOnSubmit(customer);

                        db.SubmitChanges();

                        MessageBox.Show(
                            "Customer added successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }

                    this.DialogResult = DialogResult.OK;

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Operation failed: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // ========================================
        // 10. CANCEL BUTTON
        // ========================================

        private void btnCancel_Click(
            object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

            this.Close();
        }
    }
}
